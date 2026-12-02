using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Core.Baseline.Serialize
{
	public interface IBaselineDeserializerFactory
	{
		IBaselineDeserializer Create(string format);
	}
}
