using SentinelFIM.Core.Monitoring;
using SentinelFIM.Core.Monitoring.Baseline;
using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Infrastructure.Monitoring
{
	public class IntegrityMonitorFactory : IIntegrityMonitorFactory
	{
		private readonly IEnumerable<IIntegrityMonitor> _providers;
		public IntegrityMonitorFactory(IEnumerable<IIntegrityMonitor> providers)
		{
			_providers = providers;
		}

		public IIntegrityMonitor Create(string engine)
		{
			var providerInstance = _providers.FirstOrDefault(p => p.Engine.Equals(engine, StringComparison.OrdinalIgnoreCase));

			return providerInstance ?? throw new ArgumentException($"No storage provider found for identifier '{engine}'", nameof(engine));
		}
	}
}
