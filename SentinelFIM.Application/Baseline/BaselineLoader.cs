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
		private readonly IBaselineStorageProvider _baselineStorageProvider;
		public BaselineLoader(IBaselineDeserializer baselineDeserializer, ILogger<BaselineLoader> logger, IBaselineStorageProvider baselineStorageProvider)
		{
			_baselineDeserializer = baselineDeserializer;
			_logger = logger;
			_baselineStorageProvider = baselineStorageProvider;
		}

		public BaselineDocument LoadBaseline(string path)
		{
			using var stream = _baselineStorageProvider.Load(path);
			return _baselineDeserializer.Deserialize(stream);	
		}
	}
}
