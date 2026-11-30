using SentinelFIM.Core.Baseline;
using SentinelFIM.Core.Baseline.Format;
using SentinelFIM.Core.Baseline.Models;
using SentinelFIM.Core.Baseline.Models.Baseline;
using SentinelFIM.Core.Identifiers;
using SentinelFIM.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Infrastructure.Baseline.Store.Json
{
	// Composite interface representing a baseline storage provider.
	// Reader and Writer were separated to reduce unnecessary dependencies
	// for consumers that only require one capability.
	public class JsonBaselineComposite : ICompositeBaseline
	{
		public string Format => OutputFormat.Json;

		private readonly IBaselineDeserializer _baselineReader;
		private readonly IBaselineSerializer _baselineWriter;

		public JsonBaselineComposite(IBaselineDeserializer baselineReader, IBaselineSerializer baselineWriter)
		{
			_baselineReader = baselineReader;
			_baselineWriter = baselineWriter;
		}	

		public BaselineDocument Deserialize(Stream stream)
		{
			return _baselineReader.Deserialize(stream);
		}

		public Stream Serialize(BaselineDocument baselineDocument)
		{
			return _baselineWriter.Serialize(baselineDocument);
		}
	}
}
