using Microsoft.Extensions.Logging;
using SentinelFIM.Application.Monitoring;
using SentinelFIM.Console.Commands.BaselineCommands.Settings;
using SentinelFIM.Core.Baseline.Storage;
using SentinelFIM.Core.Identifiers;
using SentinelFIM.Core.Monitoring.Baseline;
using SentinelFIM.Core.Monitoring.Models;
using SentinelFIM.Core.Monitoring.Models.Monitoring;
using Spectre.Console;
using Spectre.Console.Cli;

namespace SentinelFIM.Console.Commands.BaselineCommands
{
	public class MonitorBaselineCommand : Command<MonitorBaselineSettings>
	{
		private readonly MonitorBaselineUseCase _monitorBaselineUsecase;
		private readonly ILogger<MonitorBaselineCommand> _logger;

		// Starts at 9 so the first interval warning is shown immediately.
		// Afterwards, the warning is only shown every 10 occurrences.
		private int counter = 9;
		public MonitorBaselineCommand(MonitorBaselineUseCase monitorBaselineUsecase, 
			ILogger<MonitorBaselineCommand> logger)
		{
			_monitorBaselineUsecase = monitorBaselineUsecase;
			_logger = logger;
		}

		private void CheckOnce(MonitorBaselineSettings settings, CancellationToken cancellationToken)
		{

			_logger.LogInformation("Checking baseline file {BaselinePath} for changes", settings.Baseline);
			IEnumerable<MonitoringAlert> results = [];
			if (settings.Storage == StorageProvider.Azure)
				results = _monitorBaselineUsecase.CheckBaseline(
					settings.Baseline,settings.Storage, 
					settings.Engine,
					new AzureBlobProviderOptions(settings.StorageAccount!, settings.Container!), 
					cancellationToken);
			else
				results = _monitorBaselineUsecase.CheckBaseline(
					settings.Baseline, settings.Storage,
					settings.Engine,
					null, cancellationToken);
			int count = 0;
			
			foreach (var result in results)
			{
				count++;
				AnsiConsole.MarkupLine($"[bold red]Alert:[/] {result.AlertType}");
				AnsiConsole.MarkupLine($"[bold yellow]Message:[/] {result.AlertMessage}");
				AnsiConsole.MarkupLine($"[bold yellow]Path:[/] {result.Path}");
				if (result.LastModified != null) AnsiConsole.MarkupLine($"[bold yellow]Last Modified:[/] {result.LastModified?.ToLocalTime().ToString()}");
				else AnsiConsole.MarkupLine($"[bold yellow]Last Modified:[/] N/A");
				if(result.AlertType is AlertType.FileSizeChanged && result.PreviousValue != null && result.CurrentValue != null)
				{
					AnsiConsole.MarkupLine($"[bold yellow]Previous Value:[/] {result.PreviousValue} bytes");
					AnsiConsole.MarkupLine($"[bold yellow]Current Value:[/] {result.CurrentValue} bytes");
				}
				else
				{
					if(result.PreviousValue != null && result.CurrentValue != null)
					{
						AnsiConsole.MarkupLine($"[bold yellow]Previous Value:[/] {result.PreviousValue}");
						AnsiConsole.MarkupLine($"[bold yellow]Current Value:[/] {result.CurrentValue}");
					}
					else
					{
						AnsiConsole.MarkupLine($"[bold yellow] Previous Value:[/] N/A");
						AnsiConsole.MarkupLine($"[bold yellow] Current Value:[/] N/A");
					}
				}
				AnsiConsole.MarkupLine($"[bold yellow]Timestamp:[/] {result.Timestamp.ToLocalTime().ToString()}");

				var rule = new Rule($"[bold red]End of Alert[/]").RuleStyle("red").DottedBorder();
				AnsiConsole.Write(rule);
				AnsiConsole.WriteLine();
			}
			if(count == 0)
			{
				_logger.LogInformation("No changes detected in baseline file: {BaselinePath}", settings.Baseline);
				AnsiConsole.MarkupLine($"[yellow]No changes detected in baseline file: {settings.Baseline}[/]");
				return;
			}
		}
		private void OnStatusChanged(object? sender, MonitoringStatus status)
		{

			if (status.Status == MonitoringStatusType.Started)
			{
				AnsiConsole.MarkupLine($"[green]Monitoring started at {status.TimeStamp.ToLocalTime()}[/]");
			}
			else if (status.Status == MonitoringStatusType.Stopped)
			{
				AnsiConsole.MarkupLine($"[red]Monitoring stopped at {status.TimeStamp.ToLocalTime()}[/]");
			}
			else if (status.Status == MonitoringStatusType.Error)
			{
				AnsiConsole.MarkupLine($"[red]Monitoring error at {status.TimeStamp.ToLocalTime()}[/]");
			}
			else if (status.Status == MonitoringStatusType.IntervalExceeded)
			{	
				counter+=1;
				if (counter == 10)
				{
					AnsiConsole.MarkupLine($"[yellow]Monitoring interval exceeded at {status.TimeStamp.ToLocalTime()}[/]");
					AnsiConsole.MarkupLine($"[yellow]{status.Message}[/]");
					counter = 0;
				}
				
			}
		}
		//Reminder to implement a way to change the monitoring implementation to prevent polling only.
		private void CheckContinuously(MonitorBaselineSettings settings, CancellationToken cancellationToken)
		{
			IEnumerable<MonitoringAlert> baselineIterator = [];

			if (settings.Storage == StorageProvider.Azure)
				baselineIterator = _monitorBaselineUsecase.MonitorBaseline(
					settings.Baseline, settings.Storage, settings.Engine,
					new AzureBlobProviderOptions(settings.StorageAccount!, settings.Container!),
					settings.Interval,
					cancellationToken);
			else
				baselineIterator = _monitorBaselineUsecase.MonitorBaseline(
					settings.Baseline, settings.Storage, settings.Engine,
					null, settings.Interval, cancellationToken);

			if(settings.Engine == MonitoringEngineProvider.Polling)
			{
				AnsiConsole.MarkupLine($"[yellow]Monitoring baseline file {settings.Baseline} using interval: {settings.Interval} seconds.[/]");
			}
			else if (settings.Engine == MonitoringEngineProvider.Event)
			{
				AnsiConsole.MarkupLine($"[yellow]Monitoring baseline file {settings.Baseline} using event-based monitoring.[/]");
			}
			else
			{
				AnsiConsole.MarkupLine($"[yellow]Monitoring baseline file {settings.Baseline}.[/]");
			}

			AnsiConsole.WriteLine();
			var panel = new Panel("[yellow]Press [bold red]Ctrl+C[/] to stop monitoring[/]").BorderColor(Color.Red);
			AnsiConsole.Write(panel);


			AnsiConsole.WriteLine();

			_monitorBaselineUsecase.StatusChanged += OnStatusChanged;

			
			try
			{
				foreach (var alert in baselineIterator)
				{
					
					var rule = new Rule($"[bold red]Alert Detected[/]").RuleStyle("red").DottedBorder();
					AnsiConsole.Write(rule);

					AnsiConsole.MarkupLine($"[blue]{alert.AlertMessage}[/]");

					AnsiConsole.WriteLine();
				}
			}
			finally
			{
				_monitorBaselineUsecase.StatusChanged -= OnStatusChanged;
			}
			return;
		}
		public override ValidationResult Validate(CommandContext context, MonitorBaselineSettings settings)
		{
			//Added to prevent showing help multiple times
			bool helpShown = false;
			var help = "[yellow]Use -h or --help for more options[/]";

			if (settings.Interval <= 0)
			{
				if(!helpShown) AnsiConsole.MarkupLine(help);
				helpShown = true;
				return ValidationResult.Error("Interval must be greater than 0");
			}

			ValidationResult ValidateStorage()
			{
				switch (settings.Storage)
				{
					case StorageProvider.Local:
					case StorageProvider.Azure:
						break;

					default:
						return ValidationResult.Error(
							"Invalid storage provider specified");
				}

				if (settings.Storage == StorageProvider.Azure &&
					string.IsNullOrWhiteSpace(settings.StorageAccount))
				{
					return ValidationResult.Error(
						"Storage account must be specified when using Azure Blob Storage");
				}

				if (settings.Storage == StorageProvider.Azure &&
					string.IsNullOrWhiteSpace(settings.Container))
				{
					return ValidationResult.Error(
						"Container must be specified when using Azure Blob Storage");
				}

				return ValidationResult.Success();
			}
			ValidationResult ValidateEngine()
			{
				switch (settings.Engine)
				{
					case MonitoringEngineProvider.Polling:
					case MonitoringEngineProvider.Event:
						break;
					default:
						return ValidationResult.Error(
							"Invalid monitoring engine specified");
				}
				return ValidationResult.Success();
			}
			var storageResult = ValidateStorage();
			if (!storageResult.Successful) return storageResult;

			var engineResult = ValidateEngine();
			if (!engineResult.Successful) return engineResult;

			return ValidationResult.Success();
		}

		public override int Execute(CommandContext context, MonitorBaselineSettings settings, CancellationToken cancellationToken)
		{
			if (settings.Once) CheckOnce(settings, cancellationToken);
			else CheckContinuously(settings, cancellationToken);
			return 0;
		}
	}
}
