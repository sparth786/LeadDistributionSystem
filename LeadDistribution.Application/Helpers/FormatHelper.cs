using LeadDistribution.Domain.Entities;
using System.Text.Json;
using System.Xml.Serialization;

namespace LeadDistribution.Application.Helpers
{
	public static class FormatHelper
	{
		public static string Convert(Lead lead, string format)
		{
			if (string.Equals(format, "JSON", StringComparison.OrdinalIgnoreCase))
			{
				return JsonSerializer.Serialize(lead);
			}

			if (string.Equals(format, "XML", StringComparison.OrdinalIgnoreCase))
			{
				var serializer = new XmlSerializer(typeof(Lead));
				using var writer = new StringWriter();
				serializer.Serialize(writer, lead);
				return writer.ToString();
			}

			throw new ArgumentException($"Invalid format '{format}'.", nameof(format));
		}
	}
}
