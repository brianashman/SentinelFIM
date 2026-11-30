using Microsoft.Extensions.Logging;
using SentinelFIM.Core.Baseline;
using SentinelFIM.Core.Files;
using SentinelFIM.Core.Hashing;
using SentinelFIM.Core.Models;

namespace SentinelFIM.Infrastructure.Baseline.Creator
{
	public class BaselineCreator 
	{
		private readonly ILogger<BaselineCreator> _logger;
		private readonly IFileProvider _fileProvider;
		private readonly IHashProvider _hashProvider;
		public BaselineCreator(ILogger<BaselineCreator> logger, IFileProvider fileProvider, IHashProvider hashProvider)
		{
			_logger = logger;
			_fileProvider = fileProvider;
			_hashProvider = hashProvider;
		}
		public IEnumerable<BaselineEntry> CreateBaseline(string path, bool isRecursive, CancellationToken cancellationToken)
		{
			if(File.Exists(path))
			{
				_logger.LogInformation("Creating baseline for file: {path}", path);
				yield return CreateBaselineEntry(path);
				yield break;
			}


			DirectoryInfo info = new(path);
			// Validate the directory path
			if(!info.Exists) throw new DirectoryNotFoundException("Directory not found: " + path);
			IEnumerable<string> files = [];
			if (isRecursive) files = _fileProvider.EnumeratePaths(path, EnumerationSearchOption.AllDirectories);
			else files = _fileProvider.EnumeratePaths(path, EnumerationSearchOption.RootOnly);

			_logger.LogInformation("Creating baseline for directory: {Path}, Recursive: {Recursive}", path, isRecursive);
			foreach (var file in files)
			{
				cancellationToken.ThrowIfCancellationRequested();
				yield return CreateBaselineEntry(file);
			}
		}

		private BaselineEntry CreateBaselineEntry(string path)
		{
			FileInfo info = new(path);

			if(!info.Exists) throw new FileNotFoundException("File not found: " + path);
			using Stream stream = File.OpenRead(path);

			return new BaselineEntry
			{
				FileName = info.Name,
				Path = Path.GetFullPath(path),
				Algorithm = _hashProvider.Algorithm,
				FileSize = info.Length,
				Hash = _hashProvider.ComputeHash(stream)
			};
		}
	}
}
