using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Core.Baseline.Models.DTOs
{
	public class XmlBaselineDocument
	{
		public required XmlBaselineMetadata Metadata { get; set; } 
		public required List<XmlBaselineEntry> Results { get; set; }
		public XmlBaselineDocument()
		{
		}
	}
}
