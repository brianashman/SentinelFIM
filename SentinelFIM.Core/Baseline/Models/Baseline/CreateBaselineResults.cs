using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Core.Baseline.Models.Baseline
{
	public record CreateBaselineResults(int FilesSaved, string OutputPath, TimeSpan Duration, long BaselineFileSize);
}
