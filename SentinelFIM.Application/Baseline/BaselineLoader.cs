using Microsoft.Extensions.Logging;
using SentinelFIM.Core.Baseline;
using SentinelFIM.Core.Baseline.Models;
using SentinelFIM.Core.Baseline.Serialize;
using SentinelFIM.Core.Baseline.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Application.Baseline
{
	public class BaselineLoader
	{
		private readonly IBaselineDeserializerFactory _baselineDeserializerFactory;
		private readonly ILogger<BaselineLoader> _logger;
		private readonly IBaselineStorageProviderFactory _baselineStorageProviderFactory;
		public BaselineLoader(IBaselineDeserializerFactory baselineDeserializerFactory, ILogger<BaselineLoader> logger, IBaselineStorageProviderFactory baselineStorageProviderFactory)
		{
			_baselineDeserializerFactory = baselineDeserializerFactory;
			_logger = logger;
			_baselineStorageProviderFactory = baselineStorageProviderFactory;
		}

		public BaselineDocument LoadBaseline(string path, string storageProvider, string format, StorageProviderOptions? options)
		{
			using var stream = _baselineStorageProviderFactory.Create(storageProvider).Load(path, options);
			return _baselineDeserializerFactory.Create(format).Deserialize(stream);	
		}
	}
}
