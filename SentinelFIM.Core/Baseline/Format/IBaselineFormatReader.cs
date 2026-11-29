using SentinelFIM.Core.Baseline.Models.Baseline;
using SentinelFIM.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Core.Baseline
{
	public interface IBaselineFormatReader
	{
		string Format { get; }
		BaselineDocument LoadBaseline(string path);
	}
}
