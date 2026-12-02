using SentinelFIM.Application.Baseline;
using SentinelFIM.Core.Baseline.Models;
using SentinelFIM.Core.Monitoring.Baseline;
using SentinelFIM.Core.Monitoring.Models.Monitoring;
using SentinelFIM.Core.Baseline.Storage;
using SentinelFIM.Core.Monitoring;
namespace SentinelFIM.Application.Monitoring
{
	public class MonitorBaselineUseCase
	{
		private readonly BaselineLoader _baselineLoader;
		private readonly IIntegrityMonitorFactory _integrityMonitorFactory;

		public MonitorBaselineUseCase(BaselineLoader baselineLoader, IIntegrityMonitorFactory integrityMonitorFactory)
		{
			_baselineLoader = baselineLoader;
			_integrityMonitorFactory = integrityMonitorFactory;
		}
		public event EventHandler<MonitoringStatus>? StatusChanged;

		public IEnumerable<MonitoringAlert> CheckBaseline(string baselinePath, string storageProvider, string engine, StorageProviderOptions? options, CancellationToken cancellationToken)
		{
			var extension = Path.GetExtension(baselinePath).TrimStart('.').ToLower();
			var baselineDocument = _baselineLoader.LoadBaseline(baselinePath, storageProvider, extension, options);
			var monitor = _integrityMonitorFactory.Create(engine);
			monitor.StatusChanged += ForwardStatusChanged;
			return monitor.Scan(new BaselineContext(baselinePath, baselineDocument), cancellationToken);
		}
		public IEnumerable<MonitoringAlert> MonitorBaseline(string baselinePath, string storageProvider, string engine, StorageProviderOptions? options, int? intervalSeconds, CancellationToken cancellationToken)
		{
			var extension = Path.GetExtension(baselinePath).TrimStart('.').ToLower();
			var baselineDocument = _baselineLoader.LoadBaseline(baselinePath, storageProvider, extension, options);
			var monitor = _integrityMonitorFactory.Create(engine);
			monitor.StatusChanged += ForwardStatusChanged;
			return monitor.Monitor(new BaselineContext(baselinePath, baselineDocument), intervalSeconds, cancellationToken);
		}
		private void ForwardStatusChanged(object? sender, MonitoringStatus e)
		{
			StatusChanged?.Invoke(sender, e);
		}
	}
}
