using SentinelFIM.Core.Baseline.Models;
using SentinelFIM.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Core.Baseline
{
	public interface IBaselineDeserializer
	{
		string Format { get; }
		BaselineDocument Deserialize(Stream stream);
	}
}
