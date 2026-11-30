using Microsoft.Extensions.Logging;
using Moq;
using SentinelFIM.Application.Baseline;
using SentinelFIM.Infrastructure.Baseline.Storage;
using SentinelFIM.Infrastructure.Baseline.Store.Json;
using SentinelFIM.Tests.Shared;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace SentinelFIM.Tests
{
	public class BaselineLoaderTests
	{
		private readonly Mock<ILogger<BaselineLoader>> _logger;
		private readonly Mock<ILogger<JsonBaselineDeserializer>> _baselineDeserializerLogger;
		private readonly Mock<ILogger<LocalBaselineStorageProvider>> _baselineStorageProviderLogger;


		private readonly BaselineLoader _baselineLoader;
		private readonly JsonBaselineDeserializer _baselineDeserializer;
		private readonly LocalBaselineStorageProvider _baselineStorageProvider;

		public BaselineLoaderTests()
		{
			_logger = new Mock<ILogger<BaselineLoader>>();
			_baselineDeserializerLogger = new Mock<ILogger<JsonBaselineDeserializer>>();
			_baselineStorageProviderLogger = new Mock<ILogger<LocalBaselineStorageProvider>>();

			_baselineDeserializer = new JsonBaselineDeserializer(_baselineDeserializerLogger.Object);
			_baselineStorageProvider = new LocalBaselineStorageProvider(_baselineStorageProviderLogger.Object);

			_baselineLoader = new BaselineLoader(_baselineDeserializer, _logger.Object, _baselineStorageProvider);
		}


		[Fact]
		public void LoadBaseline_ThrowsException_WhenBaselineFileDoesNotExist()
		{
			var testDirectoryPath = String.Empty;
			try
			{
				testDirectoryPath = FileSystemTestUtilities.CreateRandomTestDirectory();
				var nonExistentBaselineFilePath = Path.Combine(testDirectoryPath, "nonexistent_baseline.yml");

				Assert.Throws<FileNotFoundException>(() => _baselineLoader.LoadBaseline(nonExistentBaselineFilePath));
			}
			finally
			{
				FileSystemTestUtilities.DeleteTestDirectoryRecursive(testDirectoryPath);
			}
		}

		[Fact]
		public void LoadBaseline_ThrowsException_WhenBaselineFileIsInvalid()
		{
			var testDirectoryPath = String.Empty;
			try
			{
				testDirectoryPath = FileSystemTestUtilities.CreateRandomTestDirectory();
				var invalidBaselineFilePath = Path.Combine(testDirectoryPath, "invalid_baseline.txt");
				File.WriteAllText(invalidBaselineFilePath, "This is not a valid baseline file.");

				Assert.Throws<JsonException>(() => _baselineLoader.LoadBaseline(invalidBaselineFilePath));
			}
			finally
			{
				FileSystemTestUtilities.DeleteTestDirectoryRecursive(testDirectoryPath);
			}
		}
		[Fact]
		public void LoadBaseline_ThrowsException_WhenBaselineFileIsEmpty()
		{
			var testDirectoryPath = String.Empty;
			try
			{
				testDirectoryPath = FileSystemTestUtilities.CreateRandomTestDirectory();
				var emptyBaselineFilePath = Path.Combine(testDirectoryPath, "empty_baseline.txt");
				File.WriteAllText(emptyBaselineFilePath, string.Empty);

				Assert.Throws<JsonException>(() => _baselineLoader.LoadBaseline(emptyBaselineFilePath));
			}
			finally
			{
				FileSystemTestUtilities.DeleteTestDirectoryRecursive(testDirectoryPath);
			}
		}
	}
}
