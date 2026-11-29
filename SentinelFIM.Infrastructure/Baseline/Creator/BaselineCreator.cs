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
		public IEnumerable<BaselineEntry> CreateDirectoryBaseline(string directoryPath, bool isRecursive, CancellationToken cancellationToken)
		{
			_logger.LogInformation("Creating baseline for directory: {Path}, Recursive: {Recursive}", directoryPath, isRecursive);

			DirectoryInfo info = new(directoryPath);
			// Validate the directory path
			if(!info.Exists) throw new DirectoryNotFoundException("Directory not found: " + directoryPath);
			IEnumerable<string> files = [];
			if (isRecursive) files = _fileProvider.EnumeratePaths(directoryPath, EnumerationSearchOption.AllDirectories);
			else files = _fileProvider.EnumeratePaths(directoryPath, EnumerationSearchOption.RootOnly);
			foreach (var file in files)
			{
				cancellationToken.ThrowIfCancellationRequested();
				yield return CreateFileBaseline(file);
			}
		}

		public BaselineEntry CreateFileBaseline(string path)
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
