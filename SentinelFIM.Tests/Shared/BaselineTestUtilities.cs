using Microsoft.Extensions.Logging;
using Moq;
using SentinelFIM.Application.Baseline;
using SentinelFIM.Core.Baseline.Models;
using SentinelFIM.Core.Baseline.Storage;
using SentinelFIM.Core.Hashing;
using SentinelFIM.Core.Identifiers;
using SentinelFIM.Infrastructure.Baseline.Creator;
using SentinelFIM.Infrastructure.Baseline.Storage;
using SentinelFIM.Infrastructure.Baseline.Store.Json;
using SentinelFIM.Infrastructure.Baseline.Format;
using SentinelFIM.Infrastructure.Files;
using SentinelFIM.Infrastructure.Hashing;
using SentinelFIM.Core.Baseline.Format;

namespace SentinelFIM.Tests.Shared
{
	/// <summary> Provides shared baseline test dependencies. </summary>
	/// <remarks>
	/// Provides helper methods for generating test baselines.
	/// Uses JSON serialization and SHA256 hashing by default.
	/// </remarks>
	public static class BaselineTestUtilities
	{
		// Logger Mocks for testing
		private static readonly Mock<ILogger<JsonBaselineSerializer>> _loggerWriterMock = new Mock<ILogger<JsonBaselineSerializer>>();
		private static readonly Mock<ILogger<BaselineCreator>> _loggerCreatorMock = new Mock<ILogger<BaselineCreator>>();
		private static readonly Mock<ILogger<FileSystemProvider>> _loggerFSMock = new Mock<ILogger<FileSystemProvider>>();
		private static readonly Mock<ILogger<LocalBaselineStorageProvider>> _loggerStorageMock = new Mock<ILogger<LocalBaselineStorageProvider>>();
		private static readonly Mock<ILogger<JsonBaselineDeserializer>> _loggerDeserializerMock = new Mock<ILogger<JsonBaselineDeserializer>>();
		private static readonly Mock<ILogger<CreateBaselineUseCase>> _loggerUseCaseMock = new Mock<ILogger<CreateBaselineUseCase>>();

		//Composition of dependencies for testing purposes
		private static readonly SHA256HashProvider _hashProvider = new SHA256HashProvider();
		private static readonly HashProviderFactory _hashProviderFactory = new HashProviderFactory(new List<IHashProvider> { _hashProvider });
		private static readonly FileSystemProvider _fileSystemProvider = new FileSystemProvider(_loggerFSMock.Object);
		private static readonly BaselineCreator _baselineCreator = new BaselineCreator(_loggerCreatorMock.Object, _fileSystemProvider, _hashProviderFactory);
		private static readonly BaselineSerializerFactory _baselineSerializerFactory = new BaselineSerializerFactory(new List<IBaselineSerializer>
		{
			new JsonBaselineSerializer(_loggerWriterMock.Object)
		});
		private static readonly JsonBaselineDeserializer _baselineDeserializer = new JsonBaselineDeserializer(_loggerDeserializerMock.Object);
		private static readonly BaselineStorageProviderFactory _baselineStorageProviderFactory = new BaselineStorageProviderFactory(
			new List<IBaselineStorageProvider>
			{
				new LocalBaselineStorageProvider(_loggerStorageMock.Object),
			}
			);

		// Composition of the CreateBaselineUseCase for testing purposes
		private static readonly CreateBaselineUseCase _baselineUsecase = new CreateBaselineUseCase(
			_loggerUseCaseMock.Object,
			_baselineSerializerFactory,
			_baselineStorageProviderFactory,
			_baselineCreator
		);

		//Methods create baseline using Path.Combine to ensure the path is not set to exe directory
		//but rather the test fixture copy.

		/// <summary>
		/// Creates a Non-Recursive baseline as the specified path
		/// </summary>
		/// <param name="path"></param>
		public static void CreateRootBaselineAtPath(string path, CancellationToken ct)
		{
			string outputPath = Path.Combine(path, "currentfolder_baseline.json");
			var options = new CreateBaselineOptions(
				DirectoryPath: path,
				OutputPath: outputPath,
				Algorithm: AlgorithmType.SHA256,
				Format: OutputFormat.Json,
				IsRecursive: false,
				StorageProvider: StorageProvider.Local,
				StorageOptions: null
			);
			_baselineUsecase.Execute(options, ct);
		}

		/// <summary>
		/// Creates a recursive baseline at the specified path.
		/// </summary>
		/// <param name="path"></param>
		public static void CreateRecursiveBaselineAtPath(string path, CancellationToken ct)
		{
			string outputPath = Path.Combine(path, "allfolder_baseline.json");
			var options = new CreateBaselineOptions(
				DirectoryPath: path,
				OutputPath: outputPath,
				Algorithm: AlgorithmType.SHA256,
				Format: OutputFormat.Json,
				IsRecursive: true,
				StorageProvider: StorageProvider.Local,
				StorageOptions: null
			);
			_baselineUsecase.Execute(options, ct);
		}

		/// <summary>
		/// Creates both root and recursive baselines at the specified path.
		/// </summary>
		/// <param name="path"></param>
		public static void CreateAllBaselinesAtPath(string path, CancellationToken ct)
		{
			CreateRootBaselineAtPath(path, ct);
			CreateRecursiveBaselineAtPath(path, ct);
		}

		public static BaselineContext LoadBaselineContext(string baselinePath)
		{
			using var stream = _baselineStorageProviderFactory.Create(StorageProvider.Local).Load(baselinePath);
			var baselineDocument = _baselineDeserializer.Deserialize(stream);

			return new BaselineContext(baselinePath, baselineDocument);
		}

	}
}
