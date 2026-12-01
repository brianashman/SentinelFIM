using Microsoft.Extensions.Logging;
using SentinelFIM.Core.Baseline;
using SentinelFIM.Core.Baseline.Format;
using SentinelFIM.Core.Baseline.Models;
using SentinelFIM.Core.Baseline.Models.Baseline;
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
		IBaselineSerializer baselineSerializer,
		IBaselineStorageProvider baselineStorageProvider,
		BaselineCreator baselineCreator)
	{
		private readonly ILogger<CreateBaselineUseCase> _logger = logger;
		private readonly IBaselineSerializer _baselineSerializer = baselineSerializer;
		private readonly IBaselineStorageProvider _baselineStorageProvider = baselineStorageProvider;
		private readonly BaselineCreator _baselineCreator = baselineCreator;

		public CreateBaselineResults Execute(string directoryPath, string outputPath, string format, 
			bool isRecursive, CancellationToken cancellationToken)
		{
			Stopwatch timer = Stopwatch.StartNew();
			if (string.IsNullOrEmpty(Path.GetExtension(outputPath)))
				outputPath = Path.ChangeExtension(outputPath, format.ToLowerInvariant());
			string createdOutputFile = Path.GetFullPath(outputPath);
			List<BaselineEntry> baseline = [];
			baseline.AddRange(_baselineCreator.CreateBaseline(directoryPath, isRecursive, cancellationToken));

			try
			{
				_logger.LogInformation("Attempting to save baseline to path: {OutputPath}", createdOutputFile);
				if (baseline.Count == 0)
				{
					timer.Stop();
					_logger.LogWarning("No baseline data to save.");
					return new CreateBaselineResults(false, $"No Files were found to save baseline data in: {directoryPath}", 0,  String.Empty, timer.Elapsed, 0);
				}
				var metadata = new BaselineMetadata(
					OutputFormat: format,
					IsRecursive: isRecursive,
					CreatedAt: DateTime.UtcNow
				);
				BaselineDocument document = new BaselineDocument(metadata, baseline.AsReadOnly());

				using var stream = _baselineSerializer.Serialize(document);

				_baselineStorageProvider.Save(createdOutputFile, stream);
				timer.Stop();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to save baseline to path: {OutputPath}", createdOutputFile);
				timer.Stop();
				throw;
			}
			long length = new FileInfo(createdOutputFile).Length;
			return new CreateBaselineResults(true, "Baseline created successfully.", baseline.Count, createdOutputFile, timer.Elapsed, length);
		}
	}
}
