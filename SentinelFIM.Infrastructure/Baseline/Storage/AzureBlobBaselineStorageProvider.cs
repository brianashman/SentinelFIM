using Azure.Identity;
using Azure.Storage.Blobs;
using SentinelFIM.Core.Baseline.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Infrastructure.Baseline.Storage
{
	public class AzureBlobBaselineStorageProvider : IBaselineStorageProvider
	{
		private readonly BlobContainerClient _blobContainerClient;
		public AzureBlobBaselineStorageProvider(string storageAccountName, string containerName)
		{
			_blobContainerClient = new BlobContainerClient(
				new Uri($"https://{storageAccountName}.blob.core.windows.net/{containerName}"), 
				new DefaultAzureCredential());
		}

		public Stream Load(string path)
		{
			var blobClient = _blobContainerClient.GetBlobClient(path);
			MemoryStream stream = new();

			blobClient.DownloadTo(stream);

			stream.Position = 0;
			
			return stream;	
		}

		public void Save(string path, Stream data)
		{
			var blobClient = _blobContainerClient.GetBlobClient(path);
			if (data.CanSeek) data.Position = 0;
			blobClient.Upload(data, true);
		}
	}
}
