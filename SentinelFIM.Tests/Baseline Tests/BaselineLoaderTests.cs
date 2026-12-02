using Microsoft.Extensions.Logging;
using Moq;
using SentinelFIM.Application.Baseline;
using SentinelFIM.Core.Baseline;
using SentinelFIM.Core.Baseline.Storage;
using SentinelFIM.Core.Identifiers;
using SentinelFIM.Infrastructure.Baseline.Format;
using SentinelFIM.Infrastructure.Baseline.Storage;
using SentinelFIM.Infrastructure.Baseline.Store.Json;
using SentinelFIM.Tests.Shared;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace SentinelFIM.Tests.Baseline_Tests
{
	public class BaselineLoaderTests
	{
		private readonly Mock<ILogger<BaselineLoader>> _logger;
		private readonly Mock<ILogger<JsonBaselineDeserializer>> _baselineDeserializerLogger;


		private readonly BaselineLoader _baselineLoader;
		private readonly JsonBaselineDeserializer _baselineDeserializer;
		private readonly BaselineStorageProviderFactory _baselineStorageProviderFactory = new BaselineStorageProviderFactory(
			new List<IBaselineStorageProvider>
			{
				new LocalBaselineStorageProvider(new Mock<ILogger<LocalBaselineStorageProvider>>().Object),
			}
			);

		public BaselineLoaderTests()
		{
			_logger = new Mock<ILogger<BaselineLoader>>();
			_baselineDeserializerLogger = new Mock<ILogger<JsonBaselineDeserializer>>();

			_baselineDeserializer = new JsonBaselineDeserializer(_baselineDeserializerLogger.Object);

			_baselineLoader = new BaselineLoader(new BaselineDeserializerFactory(new List<IBaselineDeserializer> { _baselineDeserializer }), _logger.Object, _baselineStorageProviderFactory);
		}


		[Fact]
		public void LoadBaseline_ThrowsException_WhenBaselineFileDoesNotExist()
		{
			var testDirectoryPath = String.Empty;
			try
			{
				testDirectoryPath = FileSystemTestUtilities.CreateRandomTestDirectory();
				var nonExistentBaselineFilePath = Path.Combine(testDirectoryPath, "nonexistent_baseline.yml");

				Assert.Throws<FileNotFoundException>(() => _baselineLoader.LoadBaseline(nonExistentBaselineFilePath, StorageProvider.Local, OutputFormat.Json, null));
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

				Assert.Throws<JsonException>(() => _baselineLoader.LoadBaseline(invalidBaselineFilePath, StorageProvider.Local, OutputFormat.Json, null));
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

				Assert.Throws<JsonException>(() => _baselineLoader.LoadBaseline(emptyBaselineFilePath, StorageProvider.Local, OutputFormat.Json, null));
			}
			finally
			{
				FileSystemTestUtilities.DeleteTestDirectoryRecursive(testDirectoryPath);
			}
		}
	}
}
