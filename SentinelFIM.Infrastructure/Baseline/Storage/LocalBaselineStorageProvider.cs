using Microsoft.Extensions.Logging;
using SentinelFIM.Core.Baseline.Models.Baseline;
using SentinelFIM.Core.Baseline.Storage;
using SentinelFIM.Core.Identifiers;
using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Infrastructure.Baseline.Storage
{
	public class LocalBaselineStorageProvider : IBaselineStorageProvider
	{
		private readonly ILogger<LocalBaselineStorageProvider> _logger;
		public LocalBaselineStorageProvider(ILogger<LocalBaselineStorageProvider> logger)
		{
			_logger = logger;
		}

		public string Identifier => StorageProvider.Local;

		public Stream Load(string path, StorageProviderOptions? options = null)
		{
			if (!File.Exists(path))
			{
				_logger.LogError("Baseline file not found at path: {Path}", path);
				throw new FileNotFoundException($"Baseline file not found at path: {path}");
			}
			_logger.LogInformation("Loading baseline from path: {Path}", path);
			return new FileStream(path, FileMode.Open, FileAccess.Read);
		}

		public void Save(string path, Stream data, StorageProviderOptions? options = null)
		{
			if(data.CanSeek) data.Position = 0;
			_logger.LogInformation("Saving baseline to local storage at path: {Path}", path);
			using var fileStream = new FileStream(path, FileMode.Create);
			data.CopyTo(fileStream);
		}

	}
}
