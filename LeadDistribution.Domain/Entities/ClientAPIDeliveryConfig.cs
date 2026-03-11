namespace LeadDistribution.Domain.Entities
{
	public class ClientAPIDeliveryConfig
	{
		public int ClientId { get; set; }
		public Client Client { get; set; } = null!;

		public required string ApiToken { get; set; }
		public required string AuthHeaderName { get; set; }
		public string? AuthScheme { get; set; }
	}
}
