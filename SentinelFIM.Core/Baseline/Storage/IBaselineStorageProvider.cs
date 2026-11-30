using SentinelFIM.Core.Baseline.Models.Baseline;
using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Core.Baseline.Storage
{
	public interface IBaselineStorageProvider
	{
		void Save(string path, Stream data);
		Stream Load(string path);
	}
}
