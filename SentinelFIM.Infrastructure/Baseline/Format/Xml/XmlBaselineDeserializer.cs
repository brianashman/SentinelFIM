using Microsoft.Extensions.Logging;
using SentinelFIM.Core.Baseline;
using SentinelFIM.Core.Baseline.Models;
using SentinelFIM.Core.Baseline.Models.DTOs;
using SentinelFIM.Core.Identifiers;
using System.Numerics;
using System.Xml;
using System.Xml.Serialization;

namespace SentinelFIM.Infrastructure.Baseline.Format.Xml
{
	public class XmlBaselineDeserializer : IBaselineDeserializer
	{
		public string Format => OutputFormat.XML;
		private static readonly XmlReaderSettings _xmlReaderSettings = new XmlReaderSettings
		{
			ValidationType = ValidationType.None,
		};
		private readonly ILogger<XmlBaselineDeserializer> _logger;
		public XmlBaselineDeserializer(ILogger<XmlBaselineDeserializer> logger)
		{
			_logger = logger;
		}

		public BaselineDocument Deserialize(Stream stream)
		{
			_logger.LogInformation("Loading baseline from stream.");
			try
			{
				
				using var xmlReader = XmlReader.Create(stream, _xmlReaderSettings);
				var serializer = new XmlSerializer(typeof(XmlBaselineDocument));
				if (serializer.Deserialize(xmlReader) is XmlBaselineDocument xmlBaselineDocument)
				{
					return new BaselineDocument
					(
						Metadata: new BaselineMetadata
						(
							OutputFormat: xmlBaselineDocument.Metadata.OutputFormat,
							RootPath: xmlBaselineDocument.Metadata.RootPath,
							CreatedAt: xmlBaselineDocument.Metadata.CreatedAt,
							IsRecursive: xmlBaselineDocument.Metadata.IsRecursive
						),
						Results: xmlBaselineDocument.Results.Select(r => new BaselineEntry
						{
							FileName = r.FileName,
							Path = r.Path,
							Hash = r.Hash,
							Algorithm = r.Algorithm,
							FileSize = r.FileSize,
							CreatedAt = r.CreatedAt
						}).ToList()
					);
				}
				else
				{
					throw new InvalidOperationException("Failed to load baseline.");
				}
			}
			catch (InvalidOperationException ex)
			{
				_logger.LogError("Failed to deserialize baseline file, Error: {Error}.", ex.Message);
				throw;
			}
		}
	}
}
