using Microsoft.Extensions.Logging;
using Moq;
using SentinelFIM.Core.Baseline;
using SentinelFIM.Core.Files;
using SentinelFIM.Core.Hashing;
using SentinelFIM.Infrastructure.Baseline.Creator;
using SentinelFIM.Tests.Shared;

namespace SentinelFIM.Tests.Baseline_Tests
{
	public class BaselineCreatorTests : IDisposable
	{
		private readonly BaselineCreator _baselineCreator;
		private readonly Mock<IFileProvider> _fileProviderMock;
		private readonly Mock<IHashProviderFactory> _hashProviderFactoryMock;
		private readonly Mock<ILogger<BaselineCreator>> _loggerMock;

		private readonly TimeSpan _timeout = TimeSpan.FromSeconds(10);

		private readonly HashSet<string> _testPaths;
		private readonly string _testDirectoryPath;
		private readonly string _testHashAlgorithm = "SHA256"; // Default hash algorithm for testing
		private readonly string _testHashValue = "HashValue"; // Default hash value for testing
		private void Setup()
		{			
			_fileProviderMock.Setup(fp => fp.EnumeratePaths(_testDirectoryPath, It.IsAny<string>())).Returns(_testPaths);

			_hashProviderFactoryMock.Setup(h => h.Create(_testHashAlgorithm).Algorithm).Returns(_testHashAlgorithm);
			_hashProviderFactoryMock.Setup(h => h.Create(_testHashAlgorithm).ComputeHash(It.IsAny<Stream>())).Returns(_testHashValue);
		}
		
		public BaselineCreatorTests()
		{
			_loggerMock = new Mock<ILogger<BaselineCreator>>();
			_fileProviderMock = new Mock<IFileProvider>();
			_hashProviderFactoryMock = new Mock<IHashProviderFactory>();
			
			string[] testFiles = ["file1.txt", "file2.txt", "file3.txt"];
			_testDirectoryPath = FileSystemTestUtilities.CreateRandomTestDirectoryWithFiles(testFiles);
			_testPaths = FileSystemTestUtilities.CreateExpectedPaths(_testDirectoryPath, testFiles);
			
			Setup();

			_baselineCreator = new BaselineCreator(_loggerMock.Object, _fileProviderMock.Object, _hashProviderFactoryMock.Object);
		}


		[Fact]
		public void CreateBaseline_FilePath_ReturnsExpectedScanResult()
		{
			using var cts = new CancellationTokenSource(_timeout);

			var fileName = "file1.txt";
			var targetPath = Path.Combine(_testDirectoryPath, fileName);
			BaselineEntry result = _baselineCreator.CreateBaseline(targetPath, _testHashAlgorithm, isRecursive: false, cts.Token).First();

			Assert.Equal(_testHashValue, result.Hash);
			Assert.Equal(_testHashAlgorithm, result.Algorithm);
			Assert.Equal(fileName, result.FileName);
			Assert.Equal(targetPath, result.Path);

			var expectedSize = new FileInfo(targetPath).Length;
			Assert.Equal(expectedSize, result.FileSize);
		}
		//Create Directory Baseline is Separated into two cases, one for RootOnly and another for AllDirectories to ensure both search options are tested.
		//No need for parameterized tests here, there are only two cases.
		[Fact]
		public void CreateBaseline_Directory_RootOnly_ReturnsExpectedScanResults()
		{
			using var cts = new CancellationTokenSource(_timeout);

			var results = _baselineCreator.CreateBaseline(_testDirectoryPath, _testHashAlgorithm, false, cts.Token).ToList();
			Assert.Equal(_testPaths.Count, results.Count);
			foreach (var result in results)
			{
				Assert.Equal(Path.GetFileName(result.Path), result.FileName);
				Assert.Equal(_testHashValue, result.Hash);
				Assert.Equal(_testHashAlgorithm, result.Algorithm);
				Assert.Contains(result.Path, _testPaths);
				var expectedSize = new FileInfo(result.Path).Length;
				Assert.Equal(expectedSize, result.FileSize);
			}
		}
		[Fact]
		public void CreateBaseline_Directory_Recursive_ReturnsExpectedScanResults()
		{
			using var cts = new CancellationTokenSource(_timeout);

			var subDirectoryName = "subdir";
			var subDirectoryPath = FileSystemTestUtilities.CreateSubDirectory(_testDirectoryPath, subDirectoryName);
			FileSystemTestUtilities.AddFilesToDirectory(subDirectoryPath, "test1.txt", "test2.txt", "test3.txt");

			_testPaths.UnionWith(FileSystemTestUtilities.CreateExpectedPaths(subDirectoryPath, "test1.txt", "test2.txt", "test3.txt"));

			var results = _baselineCreator.CreateBaseline(_testDirectoryPath, _testHashAlgorithm, true, cts.Token).ToList();

			Assert.Equal(_testPaths.Count, results.Count);
			foreach (var result in results)
			{
				Assert.Equal(Path.GetFileName(result.Path), result.FileName);
				Assert.Equal(_testHashValue, result.Hash);
				Assert.Equal(_testHashAlgorithm, result.Algorithm);
				Assert.Contains(result.Path, _testPaths);
				var expectedSize = new FileInfo(result.Path).Length;
				Assert.Equal(expectedSize, result.FileSize);
			}
		}

		void IDisposable.Dispose() => FileSystemTestUtilities.DeleteTestDirectoryRecursive(_testDirectoryPath);
	}
}
