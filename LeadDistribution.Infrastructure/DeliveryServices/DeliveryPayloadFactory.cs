using LeadDistribution.Application.Helpers;
using LeadDistribution.Domain.Entities;

namespace LeadDistribution.Infrastructure.DeliveryServices
{
	public static class DeliveryPayloadFactory
	{
		public static DeliveryPayload Create(Lead lead, Client client)
		{
			var normalizedFormat = client.Format.Trim().ToUpperInvariant();
			var payload = FormatHelper.Convert(lead, normalizedFormat);

			return normalizedFormat switch
			{
				"JSON" => new DeliveryPayload(payload, "application/json", ".json"),
				"XML" => new DeliveryPayload(payload, "application/xml", ".xml"),
				_ => throw new InvalidOperationException($"Unsupported client format '{client.Format}'.")
			};
		}
	}

	public sealed record DeliveryPayload(string Content, string ContentType, string FileExtension);
}
