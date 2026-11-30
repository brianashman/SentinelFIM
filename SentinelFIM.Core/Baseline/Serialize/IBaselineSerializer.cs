using SentinelFIM.Core.Baseline.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Core.Baseline.Format
{
	public interface IBaselineSerializer
	{
		string Format { get; }
		Stream Serialize(BaselineDocument baselineDocument);
	}
}
