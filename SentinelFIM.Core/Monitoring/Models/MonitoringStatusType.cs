using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Core.Monitoring.Models
{
	public enum MonitoringStatusType
	{
		Started, 
		Stopped,
		IntervalExceeded,
		Error,
	}
}
