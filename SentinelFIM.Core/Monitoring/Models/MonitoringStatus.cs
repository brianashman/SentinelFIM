using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Core.Monitoring.Models.Monitoring
{
	public record MonitoringStatus(MonitoringStatusType Status, string Message, DateTime TimeStamp);
}
