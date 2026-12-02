using Microsoft.Extensions.Logging;
using SentinelFIM.Core.Baseline;
using SentinelFIM.Core.Baseline.Models;
using SentinelFIM.Core.Hashing;
using SentinelFIM.Core.Identifiers;
using SentinelFIM.Core.Monitoring.Baseline;
using SentinelFIM.Core.Monitoring.Models;
using SentinelFIM.Core.Monitoring.Models.Monitoring;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace SentinelFIM.Infrastructure.Monitoring.Baseline
{
	public class EventBaselineFileMonitor : IIntegrityMonitor
	{
		private readonly ILogger<EventBaselineFileMonitor> _logger;
		private readonly Dictionary<string, BaselineEntry> _inMemoryBaseline;
		private readonly IHashProviderFactory _hashProviderFactory;
		private BaselineContext? _cachedContext;
		
		public event EventHandler<MonitoringStatus>? StatusChanged;
		private readonly ConcurrentQueue<MonitoringAlert> _alertQueue = new();

		public string Engine => MonitoringEngineProvider.Event;

		public EventBaselineFileMonitor(ILogger<EventBaselineFileMonitor> logger, IHashProviderFactory hashProviderFactory)
		{
			_logger = logger;
			_hashProviderFactory = hashProviderFactory;
			_inMemoryBaseline = new Dictionary<string, BaselineEntry>();
		}


		private void LoadBaselineIntoMemory(BaselineContext context)
		{
			_logger.LogInformation("Loading baseline from file: {Path}", context.Path);
			_inMemoryBaseline.Clear();

			foreach (var item in context.BaselineDocument.Results)
			{
				_inMemoryBaseline.Add(item.Path, item);
			}
		}
		private IEnumerable<string> GetPaths()
		{
			if (!_inMemoryBaseline.Any())
			{
				_logger.LogWarning("No baseline loaded. Please load a baseline before checking against it.");
				throw new InvalidOperationException("No baseline loaded. Please load a baseline before checking against it.");
			}
			return _inMemoryBaseline.Keys;
		}
		//No need to check if file exists in baseline, because the paths are loaded from the baseline.
		private IEnumerable<MonitoringAlert> Compare(string path)
		{
			//if the path is not in the baseline, we cannot compare it, so we yield break the current path
			if (!_inMemoryBaseline.ContainsKey(path))
			{
				yield break;
			}
			//reminder to add more detailed information for alert message such as file sizes 
			FileInfo file = new(path);
			if (file.Exists)
			{
				FileStream stream = null!;
				for(int i  = 0; i < 3; i++)
				{
					try
					{
						stream = file.OpenRead();
						break;
					}
					catch (IOException ex)
					{
						_logger.LogWarning(ex, "Error opening file: {Path}. Retrying...", path);
						Thread.Sleep(50); 
					}
				}
				if (stream == null)
				{
					_logger.LogError("Failed to open file: {Path} after multiple attempts.", path);
					yield break;
				}
				
				var baseline = _inMemoryBaseline[path];
				var fileHash = string.Empty;
				using (stream)
				{
					fileHash = _hashProviderFactory.Create(baseline.Algorithm).ComputeHash(stream);
				}
				var baselineHash = baseline.Hash;

				var fileSize = file.Length;
				var baselineFileSize = baseline.FileSize;

				var lastModified = file.LastWriteTimeUtc;

				var fileName = file.Name;

				if (fileHash != baselineHash)
				{
					//_logger.LogWarning("Hash changed for file: {Path}. Baseline hash: {BaselineHash}, Current hash: {CurrentHash}", path, baselineHash, fileHash);
					yield return new MonitoringAlert
					(
						path,
						AlertType.HashChanged,
						$"Hash changed for file: {fileName}.",
						DateTime.UtcNow,
						lastModified,
						baselineHash,
						fileHash
					);
				}
				if (fileSize != baselineFileSize)
				{
					//_logger.LogWarning("File size changed for file: {Path}. Baseline size: {BaselineSize}, Current size: {CurrentSize}", path, baselineFileSize, fileSize);
					yield return new MonitoringAlert
					(
						path,
						AlertType.FileSizeChanged,
						$"File size changed for file: {fileName}.",
						DateTime.UtcNow,
						lastModified,
						baselineFileSize.ToString(),
						fileSize.ToString()
					);
				}
			}
			else
			{
				//Reminder to add more detailed information for alert message
				//_logger.LogWarning("File not found: {Path}. It may have been deleted or moved.", path);
				yield return new MonitoringAlert
				(
					path,
					AlertType.Deleted,
					//Cannot use file.Name because file does not exist, so we cannot get the name from the FileInfo object.
					$"File not found: {path}. It may have been deleted or moved.",
					DateTime.UtcNow,
					null,
					null,
					null
				);
			}
		}

		public IEnumerable<MonitoringAlert> Monitor(BaselineContext baselineContext, int? intervalSeconds, CancellationToken cancellationToken)
		{
			//ignore intervalSeconds for event-based monitoring, but keep it in the method signature for interface compatibility.
			var monitoringTimer = Stopwatch.StartNew();
			try
			{
				StatusChanged?.Invoke(this, new MonitoringStatus(
					MonitoringStatusType.Started,
					$"Continuous monitoring in progress for baseline file: {baselineContext.Path}",
					DateTime.UtcNow
				));
				_logger.LogInformation("Continuous monitoring started for baseline file: {Path}", baselineContext.Path);

				LoadBaselineIntoMemory(baselineContext);
				_cachedContext = baselineContext;
				bool isRecursive = baselineContext.BaselineDocument.Metadata.IsRecursive;

				using var watcher = new FileSystemWatcher();
				if(isRecursive)
				{
					watcher.Path = baselineContext.BaselineDocument.Metadata.RootPath;
					watcher.IncludeSubdirectories = true;
				}
				else watcher.Path = baselineContext.BaselineDocument.Metadata.RootPath;
				watcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size | NotifyFilters.DirectoryName;


				watcher.Changed += (_, e) =>
				{
					if (!_inMemoryBaseline.ContainsKey(e.FullPath)) return;

					foreach (var alert in Compare(e.FullPath))
					{
						_alertQueue.Enqueue(alert);
					}
				};
				watcher.Deleted += (_, e) =>
				{
					
					if (_inMemoryBaseline.ContainsKey(e.FullPath))
					{

						foreach (var alert in Compare(e.FullPath))
						{
							_alertQueue.Enqueue(alert);
						}
						return;
					}

					var affectedFiles = _inMemoryBaseline.Keys.Where(path => path.StartsWith(e.FullPath, StringComparison.OrdinalIgnoreCase)).ToList();
					foreach (var file in affectedFiles)
					{
						foreach (var alert in Compare(file))
						{
							_alertQueue.Enqueue(alert);
						}
					}
				};
				watcher.Error += (_, e) =>
				{
					_logger.LogError(
						e.GetException(),
						"FileSystemWatcher error occurred");
				};
				watcher.EnableRaisingEvents = true;
				while (!cancellationToken.IsCancellationRequested)
				{
					while(_alertQueue.TryDequeue(out var alert))
					{
						yield return alert;
					}

					Thread.Sleep(50);
				}

				cancellationToken.ThrowIfCancellationRequested();
			}
			finally
			{
				monitoringTimer.Stop();
				StatusChanged?.Invoke(this, new MonitoringStatus(
					MonitoringStatusType.Stopped,
					$"Continuous monitoring stopped - Cancellation requested.\nTotal time: {monitoringTimer.Elapsed.TotalSeconds} seconds",
					DateTime.UtcNow));
				_logger.LogInformation("Continuous monitoring stopped for baseline file: {Path}", baselineContext.Path);
			}
		}

		public IEnumerable<MonitoringAlert> Scan(BaselineContext baselineContext, CancellationToken cancellationToken)
		{
			cancellationToken.ThrowIfCancellationRequested();
			//Load the Baseline if it has not been loaded yet.
			if (_cachedContext != baselineContext)
			{
				LoadBaselineIntoMemory(baselineContext);
				_cachedContext = baselineContext;
			}

			var paths = GetPaths();
			_logger.LogInformation("Scanning files against baseline from file: {Path}", baselineContext.Path);
			//No logs for individual files to prevent flooding the log with entries.
			foreach (var item in paths)
			{
				cancellationToken.ThrowIfCancellationRequested();
				foreach (var alert in Compare(item))
				{
					yield return alert;
				}
			}
		}
	}
}
