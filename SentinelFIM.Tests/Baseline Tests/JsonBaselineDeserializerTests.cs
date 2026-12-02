using Microsoft.Extensions.Logging;
using Moq;
using SentinelFIM.Infrastructure.Baseline.Store.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace SentinelFIM.Tests.Baseline_Tests
{
	public class JsonBaselineDeserializerTests
	{
		private readonly JsonBaselineDeserializer _baselineDeserializer;
		public JsonBaselineDeserializerTests()
		{
			_baselineDeserializer = new JsonBaselineDeserializer(new Mock<ILogger<JsonBaselineDeserializer>>().Object);
		}

		[Fact]
		public void BaselineDeserializer_ShouldThrowArgumentNullException_WhenInputStreamIsNull()
		{
			// Arrange
			var nullStream = null as Stream;
			// Act & Assert
			Assert.Throws<ArgumentNullException>(() =>
			{
				var result = _baselineDeserializer.Deserialize(nullStream!);
			});
		}
		[Fact]
		public void BaselineDeserializer_ReturnsBaselineDocument_WhenInputStreamIsValid()
		{
			// Arrange
			var baselineJson = @"
			{
				""Metadata"": {
					""OutputFormat"": ""Json"",
					""CreatedAt"": ""2024-01-01T00:00:00Z"",
					""IsRecursive"": false
				},
				""Results"": [
					{
						""Algorithm"": ""SHA256"",
						""Path"": ""C:\\Test\\file1.txt"",
						""Hash"": ""abc123"",
						""FileName"": ""file1.txt"",
						""CreatedAt"": ""2024-01-01T00:00:00Z"",
						""FileSize"": 200
					}
				]
			}";
			using var stream = new MemoryStream(Encoding.UTF8.GetBytes(baselineJson));
			// Act
			var result = _baselineDeserializer.Deserialize(stream);
			// Assert
			Assert.NotNull(result);
			Assert.Equal("Json", result.Metadata.OutputFormat.ToString());
			Assert.Single(result.Results);
			Assert.Equal("C:\\Test\\file1.txt", result.Results.First().Path);
		}
		[Fact]
		public void BaselineDeserializer_ShouldThrowJsonException_WhenInputStreamIsInvalid()
		{
			// Arrange
			var invalidJson = "this is not valid JSON";
			using var stream = new MemoryStream(Encoding.UTF8.GetBytes(invalidJson));
			// Act & Assert
			Assert.Throws<JsonException>(() =>
			{
				var result = _baselineDeserializer.Deserialize(stream);
			});
		}


	}
}
