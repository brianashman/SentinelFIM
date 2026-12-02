using SentinelFIM.Core.Baseline.Format;
using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Core.Baseline.Serialize
{
	public interface IBaselineSerializerFactory
	{
		IBaselineSerializer Create(string format);
	}
}
