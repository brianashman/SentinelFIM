using SentinelFIM.Core.Baseline.Format;
using SentinelFIM.Core.Baseline.Serialize;
using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Infrastructure.Baseline.Format
{
	public class BaselineSerializerFactory : IBaselineSerializerFactory
	{
		private readonly IEnumerable<IBaselineSerializer> _serializers;
		public BaselineSerializerFactory(IEnumerable<IBaselineSerializer> serializers)
		{
			_serializers = serializers;
		}

		public IBaselineSerializer Create(string format)
		{
			var serializerInstance = _serializers.FirstOrDefault(p => p.Format.Equals(format, StringComparison.OrdinalIgnoreCase));
			return serializerInstance ?? throw new ArgumentException($"No storage provider found for identifier '{format}'", nameof(format));
		}
	}
}
