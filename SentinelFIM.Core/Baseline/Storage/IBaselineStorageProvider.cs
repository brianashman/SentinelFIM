using SentinelFIM.Core.Baseline.Models.Baseline;
using SentinelFIM.Core.Identifiers;
using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Core.Baseline.Storage
{
	public interface IBaselineStorageProvider
	{
		string Identifier { get; }
		void Save(string path, Stream data, StorageProviderOptions? options = null);
		Stream Load(string path, StorageProviderOptions? options = null);
	}
}
