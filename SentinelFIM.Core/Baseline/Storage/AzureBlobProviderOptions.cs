using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Core.Baseline.Storage
{
	public sealed record AzureBlobProviderOptions(string StorageAccountName, string ContainerName) : StorageProviderOptions;
}
