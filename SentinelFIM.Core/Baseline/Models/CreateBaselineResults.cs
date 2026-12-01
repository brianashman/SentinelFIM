using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Core.Baseline.Models.Baseline
{
	public record CreateBaselineResults(bool IsSuccess, string Message, int FilesSaved, string OutputPath, TimeSpan Duration, long BaselineFileSize);
}
