using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging;
using SentinelFIM.Application.Baseline;
using SentinelFIM.Console.Commands.BaselineCommands.Settings;
using SentinelFIM.Core.Baseline.Format;
using SentinelFIM.Core.Baseline.Models.Baseline;
using SentinelFIM.Core.Baseline.Storage;
using SentinelFIM.Core.Identifiers;
using SentinelFIM.Core.Models;
using Spectre.Console;
using Spectre.Console.Cli;
using System.Diagnostics;
using System.Timers;
using System.Xml.Schema;

namespace SentinelFIM.Console.Commands.BaselineCommands
{
	//Reminder to move preview logic to use case and add unit tests for preview.
	public class CreateBaselineCommand: Command<CreateBaselineSettings>
	{
		private readonly CreateBaselineUseCase _baselineCreator;
		private readonly ILogger<CreateBaselineCommand> _logger;
		private readonly Core.Files.IFileProvider _fileProvider;
		public CreateBaselineCommand(CreateBaselineUseCase baselineCreator, ILogger<CreateBaselineCommand> logger, Core.Files.IFileProvider fileProvider)
		{
			_baselineCreator = baselineCreator;
			_logger = logger;
			_fileProvider = fileProvider;
		}
		private void DisplayEnumerationResults(IReadOnlyList<string> values, int count, string path, bool isRecursive)
		{
			var directoryCount = values
				.Select(Path.GetDirectoryName)
				.Where(dir => !string.IsNullOrEmpty(dir))
				.Distinct(StringComparer.OrdinalIgnoreCase)
				.Count();

			var table = new Table()
				.RoundedBorder()
				.BorderColor(Color.Green)
				.AddColumn("Metric")
				.AddColumn(new TableColumn("Value").RightAligned())
				.AddColumn(new TableColumn("Description").LeftAligned());

			table.AddRow("Files discovered", count.ToString("N0"), "The total number of files found in the specified path.");
			table.AddRow("Directories discovered", directoryCount.ToString("N0"), "The total number of directories included in enumeration.");
			AnsiConsole.MarkupLine($"[bold yellow]Enumeration Results:[/]");
			AnsiConsole.Write(table);

			AnsiConsole.WriteLine();
			//Note to implement later

			var directories = Directory.EnumerateDirectories(path, "*", isRecursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly);
			if (directories == null) return;

			AnsiConsole.MarkupLine($"[bold yellow]Directory Tree:[/]");
			var tree = new Tree($"[blue]{Markup.Escape(path)} [/]");
			foreach (var item in directories!)
			{
				var subDirectory = Path.GetFullPath(item);
				tree.AddNode($"[blue]{Markup.Escape(subDirectory.ToString()!)}[/]");
			}

			AnsiConsole.Write(tree);

		}
		private void PreviewBaseline(string path, bool isRecursive)
		{
			Stopwatch timer = new();
			timer.Start();
			//No additional logs needed here, preview is console only.
			_logger.LogInformation("Previewing baseline creation for path: {Path}", path);
			List<string> values = new();

			//Reminder to add specific file provider to scan. (For Factory)
			AnsiConsole.MarkupLine($"[yellow]Baseline preview for path: {path}[/]");
			AnsiConsole.Status()
				.Spinner(Spinner.Known.Shark)
				.SpinnerStyle(Style.Parse("green"))
				.Start("Enumerating files...", ctx =>
				{
					values = [.. _fileProvider.EnumeratePaths(path, isRecursive ? EnumerationSearchOption.AllDirectories : EnumerationSearchOption.RootOnly)];
					//Task.Delay(100).Wait(); // Add a small delay for testing purposes
					ctx.Status("Done");
					// Add a small delay for testing purposes
					//Task.Delay(100).Wait();

					timer.Stop();
					AnsiConsole.WriteLine();
				});
			timer.Stop();
			var count = values.Count;

			// Display the time taken in a more readable format if the elapsed time is greater than 1 second
			var timeFormat = timer.ElapsedMilliseconds switch
			{
				> 1000 => $"[yellow]Time taken:[/] [bold]{timer.ElapsedMilliseconds / 1000.0:F2}[/] s",
				_ => $"[yellow]Time taken:[/] [bold]{timer.ElapsedMilliseconds}[/] ms",
			};

			AnsiConsole.MarkupLine(timeFormat);
			AnsiConsole.MarkupLine($"[yellow]Files processed:[/] [bold]{count}[/]");
			AnsiConsole.MarkupLine($"[green]Preview complete[/]");
			AnsiConsole.WriteLine();

			DisplayEnumerationResults(values, count, path, isRecursive);
			return;
		}

		public override ValidationResult Validate(CommandContext context, CreateBaselineSettings settings)
		{
			// Validate output path is specified when not in preview mode
			ValidationResult ValidateOutputPathNotInPreview()
			{
				if (string.IsNullOrWhiteSpace(settings.OutputFile) && !settings.Preview)
				{
					var result = ValidationResult.Error("Output Path must be specified with -o or --output");
					AnsiConsole.MarkupLine("[yellow]Use -h or --help for more options[/]");
					return result;
				}
				return ValidationResult.Success();
			}

			// Validate preview mode does not specify an output path
			ValidationResult ValidatePreviewMode()
			{
				if (settings.Preview && !string.IsNullOrWhiteSpace(settings.OutputFile))
				{
					var result = ValidationResult.Error("Cannot specify an output file when using --preview");
					AnsiConsole.MarkupLine("[yellow]Use -h or --help for more options[/]");
					return result;
				}
				return ValidationResult.Success();
			}

			//Validate Correct Storage Provider is specified
			ValidationResult ValidateStorage()
			{
				switch(settings.Storage)
				{
					case StorageProvider.Local:
					case StorageProvider.Azure:
						break;
					default:
						return ValidationResult.Error("Invalid storage provider specified");
				}
				// Validate azure blob storage requires an output file to be specified
				if (settings.Storage == StorageProvider.Azure && string.IsNullOrWhiteSpace(settings.OutputFile))
				{
					return ValidationResult.Error("Output file must be specified when using Azure Blob Storage");
				}
				if(settings.Storage == StorageProvider.Azure && string.IsNullOrWhiteSpace(settings.StorageAccount))
				{
					return ValidationResult.Error("Storage account must be specified when using Azure Blob Storage");
				}
				if(settings.Storage == StorageProvider.Azure && string.IsNullOrWhiteSpace(settings.Container))
				{
					return ValidationResult.Error("Container must be specified when using Azure Blob Storage");
				}

				return ValidationResult.Success();
			}


			//Reminder to add additional supported formats as they are implemented. Currently only JSON is supported.
			ValidationResult ValidateFormat()
			{
				string[] supportedFormats = 
					[
					"json",
					];
				var formatValid = supportedFormats.Contains(settings.Format, StringComparer.OrdinalIgnoreCase);
				if (!formatValid) return ValidationResult.Error($"Invalid format specified: {settings.Format}. Only 'json' is currently supported.");

				return ValidationResult.Success();
			}

			ValidationResult ValidateOtherIdentifiers()
			{
				switch (settings.Algorithm)
				{
					case AlgorithmType.SHA256:
						break;
					case AlgorithmType.SHA512:
						break;
					case AlgorithmType.SHA384:
						break;
					case AlgorithmType.SHA1:
						AnsiConsole.MarkupLine($"[yellow]SHA1 is deprecated and insecure it is recommended to use stronger algorithms like SHA256 or SHA512.[/]");
						AnsiConsole.WriteLine();
						break;
					case AlgorithmType.MD5:
						AnsiConsole.MarkupLine($"[yellow]MD5 is deprecated and insecure it is recommended to use stronger algorithms like SHA256 or SHA512.[/]");
						AnsiConsole.WriteLine();
						break;
					default:
						return ValidationResult.Error($"Invalid hash algorithm specified: {settings.Algorithm}. Run 'sentinelfim info' for all supported algorithms.");
				}

				return ValidationResult.Success();
			}


			//Return on the first error instead of accumulating.
			var storageResult = ValidateStorage();
			if (!storageResult.Successful) return storageResult;
			
			var formatResult = ValidateFormat();
			if (!formatResult.Successful) return formatResult;

			var outputPathResult = ValidateOutputPathNotInPreview();
			if (!outputPathResult.Successful) return outputPathResult;
			
			var previewResult = ValidatePreviewMode();
			if (!previewResult.Successful) return previewResult;

			var otherIdentifiersResult = ValidateOtherIdentifiers();
			if (!otherIdentifiersResult.Successful) return otherIdentifiersResult;

			return ValidationResult.Success();
		}
		public void CreateBaseline(CreateBaselineSettings settings, CancellationToken cancellationToken)
		{
			try
			{
				string statusMessage = settings.Storage switch
				{
					StorageProvider.Local => "Saving baseline to local storage",
					StorageProvider.Azure => "Uploading to Azure Blob Storage",
					_ => throw new InvalidOperationException("Unsupported storage type.")
				};
				AnsiConsole.MarkupLine("[blue]Note:[/] Baseline creation time depends on the number of files and the size of the directory tree.");
				
				CreateBaselineResults results = new CreateBaselineResults(false, string.Empty, 0,  String.Empty, TimeSpan.Zero, 0);
				CreateBaselineOptions? options = new CreateBaselineOptions(
							DirectoryPath: settings.Path,
							OutputPath: settings.OutputFile,
							Format: settings.Format,
							Algorithm: settings.Algorithm,
							IsRecursive: settings.IsRecursive,
							StorageProvider: settings.Storage,
							null);
				switch (settings.Storage)
				{
					case StorageProvider.Local:
						break;
					case StorageProvider.Azure:
						options = new CreateBaselineOptions(
							DirectoryPath: settings.Path,
							OutputPath: settings.OutputFile,
							Format: settings.Format,
							Algorithm: settings.Algorithm,
							IsRecursive: settings.IsRecursive,
							StorageProvider: settings.Storage,
							new AzureBlobProviderOptions
							(
								StorageAccountName: settings.StorageAccount ?? string.Empty,
								ContainerName: settings.Container ?? string.Empty
							));
						break;
					default:
						throw new InvalidOperationException("Unsupported storage type.");
				}
				AnsiConsole.Status()
					.Spinner(Spinner.Known.Dots10)
					.SpinnerStyle(Style.Parse("green"))
					.Start(statusMessage, ctx =>
					{
						results = _baselineCreator.Execute(options, cancellationToken);
						AnsiConsole.WriteLine();
					});

				if (!results.IsSuccess)
				{
					AnsiConsole.MarkupLine($"[red]{Markup.Escape(results.Message)}[/]");
					return;
				}
				
				AnsiConsole.WriteLine();

				AnsiConsole.MarkupLine($"[green]{Markup.Escape(results.Message)}[/]");
				
				AnsiConsole.MarkupLine($"[yellow]Output Path:[/] [bold]{Markup.Escape(results.OutputPath)}[/]");
				AnsiConsole.MarkupLine($"[yellow]Baseline Size:[/] [bold]{results.BaselineFileSize}[/] bytes");
				AnsiConsole.MarkupLine($"[yellow]Files Saved:[/] [bold]{results.FilesSaved}[/]");
				if(results.Duration.TotalSeconds < 1) AnsiConsole.MarkupLine($"[yellow]Time Taken:[/] [bold]{results.Duration.TotalMilliseconds:F2}[/] milliseconds");
				else AnsiConsole.MarkupLine($"[yellow]Time Taken:[/] [bold]{results.Duration.TotalSeconds:F2}[/] seconds");
				
			}
			catch(OperationCanceledException)
			{
				AnsiConsole.MarkupLine("[red]Baseline creation was canceled.[/]");
			}
			catch (Exception ex)
			{
				//if(settings.Storage == StorageProvider.Azure)
				//{
				//	_logger.LogError("Azure authentication failed for path: {Path}. Error: {Error}", settings.Path, ex.Message);
				//	AnsiConsole.MarkupLine($"[red]Azure authentication failed\nRun 'az login' and try again.[/]");
				//	return;
				//}
				AnsiConsole.MarkupLine($"[red]An error occurred while creating the baseline: {Markup.Escape(ex.Message)}[/]");
				_logger.LogError(ex, "An error occurred while creating the baseline for path: {Path}", settings.Path);
			}
		}
		public override int Execute(CommandContext context, CreateBaselineSettings settings, CancellationToken cancellationToken)
		{
			if (settings.Preview) PreviewBaseline(settings.Path, settings.IsRecursive);
			else CreateBaseline(settings, cancellationToken);
			return 0;
		}
	}
}
