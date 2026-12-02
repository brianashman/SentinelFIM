using SentinelFIM.Core.Baseline.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Application.Baseline
{
	public record CreateBaselineOptions(string DirectoryPath, string OutputPath, string Format, string Algorithm,
			bool IsRecursive, string StorageProvider, StorageProviderOptions? StorageOptions);
}
