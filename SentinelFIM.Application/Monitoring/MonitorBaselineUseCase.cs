using SentinelFIM.Application.Baseline;
using SentinelFIM.Core.Baseline.Models;
using SentinelFIM.Core.Monitoring.Baseline;
using SentinelFIM.Core.Monitoring.Models.Monitoring;

namespace SentinelFIM.Application.Monitoring
{
	public class MonitorBaselineUseCase
	{
		private readonly BaselineLoader _baselineLoader;
		private readonly IIntegrityMonitor _integrityMonitor;

		public MonitorBaselineUseCase(BaselineLoader baselineLoader, IIntegrityMonitor integrityMonitor)
		{
			_baselineLoader = baselineLoader;
			_integrityMonitor = integrityMonitor;
		}
		public event EventHandler<MonitoringStatus> StatusChanged
		{
			add { _integrityMonitor.StatusChanged += value; }
			remove { _integrityMonitor.StatusChanged -= value; }
		}

		public IEnumerable<MonitoringAlert> CheckBaseline(string baselinePath, CancellationToken cancellationToken)
		{
			var baselineDocument = _baselineLoader.LoadBaseline(baselinePath);
			return _integrityMonitor.Scan(new BaselineContext(baselinePath, baselineDocument), cancellationToken);
		}
		public IEnumerable<MonitoringAlert> MonitorBaseline(string baselinePath, int? intervalSeconds, CancellationToken cancellationToken)
		{
			var baselineDocument = _baselineLoader.LoadBaseline(baselinePath);
			return _integrityMonitor.Monitor(new BaselineContext(baselinePath, baselineDocument), intervalSeconds, cancellationToken);
		}
	}
}
