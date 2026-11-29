using SentinelFIM.Core.Baseline;
using SentinelFIM.Core.Baseline.Format;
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
	public class JsonBaselineFormat : IBaselineFormat
	{
		public string Format => OutputFormat.Json;

		private readonly IBaselineFormatReader _baselineReader;
		private readonly IBaselineFormatWriter _baselineWriter;

		public JsonBaselineFormat(IBaselineFormatReader baselineReader, IBaselineFormatWriter baselineWriter)
		{
			_baselineReader = baselineReader;
			_baselineWriter = baselineWriter;
		}	

		public BaselineDocument LoadBaseline(string path)
		{
			return _baselineReader.LoadBaseline(path);
		}

		public CreateBaselineResults SaveBaseline(string path, string outputPath, bool isRecursive, CancellationToken cancellationToken)
		{
			return _baselineWriter.SaveBaseline(path, outputPath, isRecursive, cancellationToken);
		}
	}
}
