using SentinelFIM.Console.Commands.BaselineCommands.Settings;
using Spectre.Console;
using Spectre.Console.Cli;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace SentinelFIM.Console.Commands.BaselineCommands
{
	public class InfoCommand : Command
	{
		public void DisplayInfo()
		{
			var table = new Table()
				.BorderColor(Color.Yellow);

			table.AddColumn("Component");
			table.AddColumn("Description");
			table.AddColumn("Usage");
			

			table.AddRow("[bold yellow]sentinelfim[/]", "a file integrity monitoring tool that can be used to monitor changes to files and directories",
				"sentinelfim --help");
			table.AddRow("[bold yellow]baseline[/]", "a snapshot of the current state of the files and directories being monitored", 
				"sentinelfim baseline --help");
			table.AddRow("[bold yellow]monitoring[/]", "the process of checking the files and baselines for changes [yellow](only baseline monitoring is currently supported)[/]", 
				"sentinelfim baseline monitor --help");
			table.AddRow("[bold yellow]storage[/]", "the location where the baseline is stored [yellow](note: different storage locations may require different configuration)[/]", 
				"sentinelfim baseline create --storage <storage-location>");
			table.AddRow("[bold yellow]engine[/]", "the method used to monitor the baseline", 
				"sentinelfim baseline monitor --engine <engine-provider>");

			AnsiConsole.MarkupLine("[yellow]Description:[/]");
			AnsiConsole.Write(table);

			var rule = new Rule().DashedBorder();
			AnsiConsole.Write(rule);

			var table2 = new Table()
				.BorderColor(Color.Yellow);

			table2.AddColumn("Component");
			table2.AddColumn("Description");

			table2.AddRow("[bold yellow]supported-platforms[/]", "[green]linux (tested)[/], [green]windows (tested)[/], [yellow]macOS (untested)[/]");
			table2.AddRow("[bold yellow]supported-algorithms[/]", "SHA256, sha512, sha384, [red]sha1(legacy)[/], [red]md5(legacy)[/]");
			table2.AddRow("[bold yellow]supported-storage-types[/]", "local, azure blob storage");
			table2.AddRow("[bold yellow]supported-engine-types[/]", "event, polling");
			table2.AddRow("[bold yellow]supported-formats[/]", "json, xml");

			AnsiConsole.MarkupLine("[yellow]Supported Components:[/]");
			AnsiConsole.Write(table2);
			AnsiConsole.Write(rule);

			AnsiConsole.MarkupLine("[yellow]Planned Features: [/]");
			AnsiConsole.MarkupLine("[purple]Network storage support[/]");
			AnsiConsole.MarkupLine("[purple]Hybrid monitoring engine[/]");
			AnsiConsole.MarkupLine("[purple]YAML baseline format support[/]");

			AnsiConsole.Write(rule);

			var version = Assembly.GetExecutingAssembly().GetName().Version;
			AnsiConsole.MarkupLine($"[yellow]sentinelfim version {version}[/]");
			AnsiConsole.MarkupLine("[yellow]built with .NET 11[/]");
			AnsiConsole.MarkupLine($"[blue]github: [underline]{Markup.Escape("https://github.com/brianashman/sentinelfim")}[/][/]");
		}

		public override int Execute(CommandContext context, CancellationToken cancellationToken)
		{
			DisplayInfo();
			return 0;
		}
	}
}
