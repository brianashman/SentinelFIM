using Microsoft.Extensions.Logging;
using Moq;
using SentinelFIM.Core.Baseline;
using SentinelFIM.Core.Baseline.Models;
using SentinelFIM.Core.Identifiers;
using SentinelFIM.Infrastructure.Baseline.Store.Json;
using System.Text.Json;

namespace SentinelFIM.Tests.Baseline_Tests
{
	public class JsonBaselineSerializerTests
	{
		private readonly JsonBaselineSerializer _serializer;
		
		public JsonBaselineSerializerTests()
		{
			_serializer = new JsonBaselineSerializer(new Mock<ILogger<JsonBaselineSerializer>>().Object);
		}

		[Fact]
		public void Serialize_ShouldReturnStream_WhenBaselineDocumentIsValid()
		{
			// Arrange
			var baselineDocument = new BaselineDocument
			(
				Metadata: new BaselineMetadata
				(
					OutputFormat: OutputFormat.Json,
					RootPath: @".\test-baseline.json",
					CreatedAt: DateTime.UtcNow,
					IsRecursive: false
				),
				Results: new List<BaselineEntry>
				{
					new BaselineEntry
					{
						Algorithm = AlgorithmType.SHA256,
						Path = "C:\\Test\\file1.txt",
						Hash = "abc123",
						FileName = "file1.txt",
						CreatedAt = DateTime.UtcNow,
						FileSize = 200,
					}
				}
			);
			// Act
			using var resultStream = _serializer.Serialize(baselineDocument);
			// Assert
			Assert.NotNull(resultStream);
			Assert.True(resultStream.Length > 0);
		}

		[Fact]
		public void Serialize_ShouldThrowArgumentNullException_WhenBaselineDocumentIsInvalid()
		{
			// Arrange
			var invalidBaselineDocument = null as BaselineDocument;
			// Act & Assert
			Assert.Throws<ArgumentNullException>(() =>
			{
				using var resultStream = _serializer.Serialize(invalidBaselineDocument!);
			});
		}

		
	}
}
