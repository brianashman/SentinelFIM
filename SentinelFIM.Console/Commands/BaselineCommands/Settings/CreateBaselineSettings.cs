using SentinelFIM.Core.Identifiers;
using Spectre.Console.Cli;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace SentinelFIM.Console.Commands.BaselineCommands.Settings
{
	public class CreateBaselineSettings: CommandSettings
	{
		private const string DefaultPath = ".";
		private const string DefaultAlgorithm = "sha256";

		[CommandArgument(0, "[Path]")]
		[Description("The path to create the baseline for. Defaults to the current directory")]
		[DefaultValue(DefaultPath)]
		public required string Path { get; init; }


		[CommandOption("-p|--preview")]
		[Description("Displays a summary of the baseline without saving it")]
		public bool Preview { get; init; }

		/// <summary>
		/// Reminder to add factory logic for runtime injection
		/// Removed because only one IHashProvider
		/// </summary>
		[CommandOption("-a|--algorithm <algorithm>")]
		[Description("The algorithm to use for creating the baseline")]
		[DefaultValue(AlgorithmType.SHA256)]
		public required string Algorithm { get; init; }

		[CommandOption("-o|--output <outputFile>")]
		[Description("The file to save the baseline to")]
		public required string OutputFile { get; init; }

		[CommandOption("-r|--recursive|--recurse")]
		[Description("Determines whether files are scanned in current directory or recursively")]
		[DefaultValue(false)]
		public bool IsRecursive { get; init; }

		[CommandOption("-f|--format <outputFormat>")]
		[Description("The output format the baseline will be saved as")]
		[DefaultValue(OutputFormat.Json)]
		public required string Format { get; init; }

		[CommandOption("-s|--storage <storageProvider>")]
		[Description("The storage provider for the baseline")]
		[DefaultValue(StorageProvider.Local)]
		public required string Storage { get; init; }

		[CommandOption("--storage-account <storageAccount>")]
		[Description("The azure storage account for baseline")]
		public string? StorageAccount { get; init; }

		[CommandOption("--container <container>")]
		[Description("The azure storage container name for the baseline")]
		public string? Container { get; init; }
	}
}
