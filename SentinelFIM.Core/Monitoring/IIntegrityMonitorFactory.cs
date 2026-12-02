using SentinelFIM.Core.Monitoring.Baseline;
using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Core.Monitoring
{
	public interface IIntegrityMonitorFactory
	{
		public IIntegrityMonitor Create(string engine);
	}
}
