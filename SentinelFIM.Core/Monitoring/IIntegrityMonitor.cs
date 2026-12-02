using SentinelFIM.Core.Baseline.Models;
using SentinelFIM.Core.Monitoring.Models.Monitoring;
using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Core.Monitoring.Baseline
{
	// TODO:
	// Add monitoring exporter factory.
	// Exporters selected by self-identifying format name.
	// Monitor optionally exports alerts as they are generated.
	public interface IIntegrityMonitor
	{
		public string Engine { get; }
		event EventHandler<MonitoringStatus> StatusChanged;
		IEnumerable<MonitoringAlert> Scan(BaselineContext baselineContext, CancellationToken cancellationToken); //Single Check
		//intervalSeconds is used by polling-based monitors and ignored by
		//implementations that do not require a polling interval.
		IEnumerable<MonitoringAlert> Monitor(BaselineContext baselineContext, int? intervalSeconds, CancellationToken cancellationToken); // Continuous Check
	}
}
