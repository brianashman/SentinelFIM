using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Core.Baseline.Models
{
	public record BaselineMetadata (string OutputFormat, string RootPath, DateTime CreatedAt, bool IsRecursive);
}
