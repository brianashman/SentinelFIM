using Microsoft.Extensions.Logging;
using Moq;
using SentinelFIM.Core.Baseline.Storage;
using SentinelFIM.Core.Identifiers;
using SentinelFIM.Infrastructure.Baseline.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Tests.Baseline_Tests
{
	public class AzureBlobBaselineStorageProviderTests
	{

		private readonly AzureBlobBaselineStorageProvider _provider;
		//private readonly TimeSpan _timeout = TimeSpan.FromSeconds(10);

		public AzureBlobBaselineStorageProviderTests()
		{
			var loggerMock = new Mock<ILogger<AzureBlobBaselineStorageProvider>>();
			_provider = new AzureBlobBaselineStorageProvider(loggerMock.Object);
		}

		[Fact]
		public void Identifier_ShouldReturnAzure()
		{
			// Act
			var identifier = _provider.Identifier;
			// Assert
			Assert.Equal(StorageProvider.Azure, identifier);
		}
		[Fact]
		public void Load_ShouldThrowArgumentException_WhenOptionsAreNotAzureBlobProviderOptions()
		{
			// Arrange
			var invalidOptions = new Mock<StorageProviderOptions>().Object;
			// Act & Assert
			Assert.Throws<ArgumentException>(() =>
			{
				using var storage = _provider.Load("path/to/blob", invalidOptions);
			});
		}
		[Fact]
		public void Save_ShouldThrowArgumentException_WhenOptionsAreNotAzureBlobProviderOptions()
		{
			// Arrange
			var invalidOptions = new Mock<StorageProviderOptions>().Object;
			using var dataStream = new MemoryStream(Encoding.UTF8.GetBytes("Test data"));
			// Act & Assert
			Assert.Throws<ArgumentException>(() =>
			{
				_provider.Save("path/to/blob", dataStream, invalidOptions);
			});
		}
	}
}
