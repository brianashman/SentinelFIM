namespace SentinelFIM.Core.Baseline.Models.DTOs
{
	public class XmlBaselineMetadata
	{
		public required string OutputFormat { get; set; }
		public required string RootPath { get; set; }
		public DateTime CreatedAt { get; set; }
		public bool IsRecursive { get; set; }
	}
}