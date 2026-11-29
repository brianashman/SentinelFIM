using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Core.Baseline.Models.Baseline
{
	public record BaselineDocument (BaselineMetadata Metadata, IReadOnlyCollection<BaselineEntry> Results);
}
