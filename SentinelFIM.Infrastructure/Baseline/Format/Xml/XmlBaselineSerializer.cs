using Microsoft.Extensions.Logging;
using SentinelFIM.Core.Baseline.Format;
using SentinelFIM.Core.Baseline.Models;
using SentinelFIM.Core.Baseline.Models.DTOs;
using SentinelFIM.Core.Identifiers;
using System.Xml;
using System.Xml.Serialization;

namespace SentinelFIM.Infrastructure.Baseline.Format.Xml
{
	public class XmlBaselineSerializer : IBaselineSerializer
	{
		public string Format => OutputFormat.XML;
		private readonly ILogger<XmlBaselineSerializer> _logger;
		private static readonly XmlWriterSettings _xmlWriterSettings = new XmlWriterSettings
		{
			Indent = true,
			OmitXmlDeclaration = false
		};
		public XmlBaselineSerializer(ILogger<XmlBaselineSerializer> logger)
		{
			_logger = logger;
		}

		public Stream Serialize(BaselineDocument baselineDocument)
		{
			if(baselineDocument is null)
				throw new ArgumentNullException(nameof(baselineDocument));
			try
			{
				var stream = new MemoryStream();
				_logger.LogInformation("Serializing baseline document to XML format.");

				var xmlBaselineDocument = new XmlBaselineDocument
				{
					Metadata = new XmlBaselineMetadata
					{
						OutputFormat = OutputFormat.XML,
						RootPath = baselineDocument.Metadata.RootPath,
						CreatedAt = baselineDocument.Metadata.CreatedAt,
						IsRecursive = baselineDocument.Metadata.IsRecursive
					},
					Results = new List<XmlBaselineEntry>()
				};
				
				foreach (var entry in baselineDocument.Results)
				{
					xmlBaselineDocument.Results.Add(new XmlBaselineEntry
					{
						FileName = entry.FileName,
						Path = entry.Path,
						Hash = entry.Hash,
						Algorithm = entry.Algorithm,
						FileSize = entry.FileSize,
						CreatedAt = entry.CreatedAt
					});
				}

				using var xmlWriter = XmlWriter.Create(stream, _xmlWriterSettings);
				var serializer = new XmlSerializer(typeof(XmlBaselineDocument));
				serializer.Serialize(xmlWriter, xmlBaselineDocument);
				
				xmlWriter.Flush();

				stream.Position = 0;
				return stream;
			}
			catch (Exception ex)
			{
				_logger.LogError("Failed to serialize baseline document to XML, Error: {Error}.", ex.Message);
				throw;
			}
		}
	}
}
