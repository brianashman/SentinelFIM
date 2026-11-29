using SentinelFIM.Core.Baseline.Models.Baseline;
using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Core.Baseline.Format
{
	public interface IBaselineFormatWriter
	{
		string Format { get; }
		CreateBaselineResults SaveBaseline(string path, string outputPath, bool isRecursive, CancellationToken cancellationToken);
	}
}
