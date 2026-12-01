using SentinelFIM.Core.Identifiers;
using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Core.Baseline.Storage
{
	public interface IBaselineStorageProviderFactory
	{
		IBaselineStorageProvider Create(string provider);
	}
}
