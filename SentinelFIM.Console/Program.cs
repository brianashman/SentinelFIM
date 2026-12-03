using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SentinelFIM.Application.Baseline;
using SentinelFIM.Application.Monitoring;
using SentinelFIM.Console.Commands.BaselineCommands;
using SentinelFIM.Core.Baseline;
using SentinelFIM.Core.Baseline.Format;
using SentinelFIM.Core.Baseline.Serialize;
using SentinelFIM.Core.Baseline.Storage;
using SentinelFIM.Core.Hashing;
using SentinelFIM.Core.Monitoring;
using SentinelFIM.Core.Monitoring.Baseline;
using SentinelFIM.Infrastructure.Baseline.Creator;
using SentinelFIM.Infrastructure.Baseline.Format;
using SentinelFIM.Infrastructure.Baseline.Format.Xml;
using SentinelFIM.Infrastructure.Baseline.Storage;
using SentinelFIM.Infrastructure.Baseline.Store.Json;
using SentinelFIM.Infrastructure.Hashing;
using SentinelFIM.Infrastructure.Monitoring;
using SentinelFIM.Infrastructure.Monitoring.Baseline;
using Spectre.Console.Cli;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);

builder.Logging.ClearProviders();

Log.Logger = new LoggerConfiguration()
	.MinimumLevel.Information()
	.WriteTo.File("logs/sentinelfim-.log", 
	rollingInterval: RollingInterval.Day,
	retainedFileCountLimit: 30)
	.CreateLogger();


#region Services
//Infrastructure & Core Services
builder.Services.AddSerilog(Log.Logger);
//Hashing Services and Factory
builder.Services.AddSingleton<IHashProviderFactory, HashProviderFactory>();
builder.Services.AddSingleton<IHashProvider, SHA256HashProvider>();
builder.Services.AddSingleton<IHashProvider, SHA384HashProvider>();
builder.Services.AddSingleton<IHashProvider, SHA512HashProvider>();
builder.Services.AddSingleton<IHashProvider, SHA1HashProvider>();
builder.Services.AddSingleton<IHashProvider, MD5HashProvider>();

//Json Baseline Format Services
builder.Services.AddSingleton<IBaselineDeserializer, JsonBaselineDeserializer>();
builder.Services.AddSingleton<IBaselineSerializer, JsonBaselineSerializer>();

//Xml Baseline Format Services
builder.Services.AddSingleton<IBaselineDeserializer, XmlBaselineDeserializer>();
builder.Services.AddSingleton<IBaselineSerializer, XmlBaselineSerializer>();

//Baseline Format Factories
builder.Services.AddSingleton<IBaselineSerializerFactory, BaselineSerializerFactory>();
builder.Services.AddSingleton<IBaselineDeserializerFactory, BaselineDeserializerFactory>();

//Baseline Application Services
builder.Services.AddSingleton<BaselineCreator>();
builder.Services.AddSingleton<BaselineLoader>();

//Storage Providers and Factory
builder.Services.AddSingleton<IBaselineStorageProvider, LocalBaselineStorageProvider>();
builder.Services.AddSingleton<IBaselineStorageProvider, AzureBlobBaselineStorageProvider>();
builder.Services.AddSingleton<IBaselineStorageProviderFactory, BaselineStorageProviderFactory>();

//Monitoring Services and Factory
builder.Services.AddSingleton<IIntegrityMonitorFactory, IntegrityMonitorFactory>();
builder.Services.AddTransient<IIntegrityMonitor, PollingBaselineFileMonitor>();
builder.Services.AddTransient<IIntegrityMonitor, EventBaselineFileMonitor>();

//Application Use Cases
builder.Services.AddTransient<CreateBaselineUseCase>();
builder.Services.AddTransient<MonitorBaselineUseCase>();

//File provider name conflicts with an existing IFileProvider and FileSystemProvider
//Used the full namespace for the interface as a compensating control
builder.Services.AddSingleton<SentinelFIM.Core.Files.IFileProvider, SentinelFIM.Infrastructure.Files.FileSystemProvider>();
#endregion

var registrar = new SentinelFIM.Console.Spectre.TypeRegistrar(builder.Services);
var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
	e.Cancel = true; 
	cts.Cancel();
};

var app = new CommandApp(registrar);
app.Configure(config =>
{
	config.CaseSensitivity(CaseSensitivity.None);
	config.SetApplicationVersion("1.0.0");
	config.SetApplicationName("sentinelfim");

	config.AddBranch("baseline", baseline =>
	{
		baseline.AddCommand<CreateBaselineCommand>("create")
			.WithDescription("Creates a baseline of the specified path")
			.WithExample("baseline create", "C:\\path\\to\\scan",  "--output C:\\path\\to\\output.json", "--recursive");
		baseline.AddCommand<MonitorBaselineCommand>("monitor")
			.WithDescription("Monitors the specified baseline file for changes")
			.WithExample("monitor", "C:\\path\\to\\baseline.json");
		
	});
	config.AddCommand<InfoCommand>("info")
		.WithDescription("Displays information about SentinelFIM and its components");
});

return app.Run(args, cts.Token);

