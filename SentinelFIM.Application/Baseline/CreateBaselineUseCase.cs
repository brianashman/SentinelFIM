using Microsoft.Extensions.Logging;
using SentinelFIM.Core.Baseline;
using SentinelFIM.Core.Baseline.Format;
using SentinelFIM.Core.Baseline.Models;
using SentinelFIM.Core.Baseline.Models.Baseline;
using SentinelFIM.Core.Baseline.Serialize;
using SentinelFIM.Core.Baseline.Storage;
using SentinelFIM.Infrastructure.Baseline.Creator;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace SentinelFIM.Application.Baseline
{
	public class CreateBaselineUseCase(
		ILogger<CreateBaselineUseCase> logger,
		IBaselineSerializerFactory baselineSerializerFactory,
		IBaselineStorageProviderFactory baselineStorageProviderFactory,
		BaselineCreator baselineCreator)
	{
		private readonly ILogger<CreateBaselineUseCase> _logger = logger;
		private readonly IBaselineSerializerFactory _baselineSerializerFactory = baselineSerializerFactory;
		private readonly IBaselineStorageProviderFactory _baselineStorageProviderFactory = baselineStorageProviderFactory;
		private readonly BaselineCreator _baselineCreator = baselineCreator;

		public CreateBaselineResults Execute(CreateBaselineOptions options, CancellationToken cancellationToken)
		{
			Stopwatch timer = Stopwatch.StartNew();
			long fileSize = 0;

			//Instance of Output file due to immutability of CreateBaselineOptions record type.
			string outputFileInstance = options.OutputPath;

			if (string.IsNullOrEmpty(Path.GetExtension(options.OutputPath)))
				outputFileInstance = Path.ChangeExtension(options.OutputPath, options.Format.ToLowerInvariant());

			string outputDestination = Path.GetFullPath(outputFileInstance);
			List<BaselineEntry> baseline = [];
			baseline.AddRange(_baselineCreator.CreateBaseline(options.DirectoryPath, options.Algorithm, options.IsRecursive, cancellationToken));

			try
			{
				_logger.LogInformation("Attempting to save baseline to path: {OutputPath}", outputDestination);
				if (baseline.Count == 0)
				{
					timer.Stop();
					_logger.LogWarning("No baseline data to save.");
					return new CreateBaselineResults(false, $"No Files were found to save baseline data in: {options.DirectoryPath}", 0,  String.Empty, timer.Elapsed, 0);
				}
				var metadata = new BaselineMetadata(
					OutputFormat: options.Format,
					RootPath: Path.GetFullPath(options.DirectoryPath),
					IsRecursive: options.IsRecursive,
					CreatedAt: DateTime.UtcNow
				);
				BaselineDocument document = new BaselineDocument(metadata, baseline.AsReadOnly());

				using var stream = _baselineSerializerFactory.Create(options.Format).Serialize(document);
				fileSize = stream.Length;
				_baselineStorageProviderFactory.Create(options.StorageProvider)
					.Save(outputDestination, stream, options.StorageOptions);
				timer.Stop();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to save baseline to path: {OutputPath}", outputDestination);
				timer.Stop();
				throw;
			}
			return new CreateBaselineResults(true, "Baseline created successfully.", baseline.Count, outputDestination, timer.Elapsed, fileSize);
		}
	}
}
