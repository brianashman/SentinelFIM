using Microsoft.Extensions.Logging;
using SentinelFIM.Core.Baseline;
using SentinelFIM.Core.Baseline.Models;
using SentinelFIM.Core.Baseline.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Application.Baseline
{
	public class BaselineLoader
	{
		private readonly IBaselineDeserializer _baselineDeserializer;
		private readonly ILogger<BaselineLoader> _logger;
		private readonly IBaselineStorageProviderFactory _baselineStorageProviderFactory;
		public BaselineLoader(IBaselineDeserializer baselineDeserializer, ILogger<BaselineLoader> logger, IBaselineStorageProviderFactory baselineStorageProviderFactory)
		{
			_baselineDeserializer = baselineDeserializer;
			_logger = logger;
			_baselineStorageProviderFactory = baselineStorageProviderFactory;
		}

		public BaselineDocument LoadBaseline(string path, string storageProvider, StorageProviderOptions? options)
		{
			using var stream = _baselineStorageProviderFactory.Create(storageProvider).Load(path, options);
			return _baselineDeserializer.Deserialize(stream);	
		}
	}
}
