using Azure.Identity;
using Azure.Storage.Blobs;
using Microsoft.Extensions.Logging;
using SentinelFIM.Core.Baseline.Storage;
using SentinelFIM.Core.Identifiers;
using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Infrastructure.Baseline.Storage
{
	public class AzureBlobBaselineStorageProvider : IBaselineStorageProvider
	{
		private readonly ILogger<AzureBlobBaselineStorageProvider> _logger;
		public AzureBlobBaselineStorageProvider(ILogger<AzureBlobBaselineStorageProvider> logger)
		{
			_logger = logger;
		}
		public string Identifier => StorageProvider.Azure;

		public Stream Load(string path, StorageProviderOptions? options)
		{
			if (options is not AzureBlobProviderOptions azureOptions)
			{
				_logger.LogError(
					"AzureBlobStorageOptions required for Azure Blob Storage.");

				throw new ArgumentException(
					"AzureBlobStorageOptions required for Azure Blob Storage.");
			}

			var containerClient = new BlobContainerClient(new Uri(
				$"https://{azureOptions!.StorageAccountName}.blob.core.windows.net/{azureOptions.ContainerName}"), 
				new AzureCliCredential());

			var blobClient = containerClient.GetBlobClient(path);

			MemoryStream stream = new();

			_logger.LogInformation("Loading baseline from Azure Blob Storage at path: {Path}", path);
			
			blobClient.DownloadTo(stream);

			stream.Position = 0;
			
			return stream;	
		}

		public void Save(string path, Stream data, StorageProviderOptions? options)
		{
			if (options is not AzureBlobProviderOptions azureOptions)
			{
				_logger.LogError(
					"AzureBlobStorageOptions required for Azure Blob Storage.");

				throw new ArgumentException(
					"AzureBlobStorageOptions required for Azure Blob Storage.");
			}

			var _blobContainerClient = new BlobContainerClient(new Uri(
				$"https://{azureOptions!.StorageAccountName}.blob.core.windows.net/{azureOptions.ContainerName}"),
				new AzureCliCredential());

			var blobClient = _blobContainerClient.GetBlobClient(path);

			_logger.LogInformation("Saving baseline to Azure Blob Storage at path: {Path}", path);
			
			if (data.CanSeek) data.Position = 0;
			blobClient.Upload(data, true);
		}
	}
}
