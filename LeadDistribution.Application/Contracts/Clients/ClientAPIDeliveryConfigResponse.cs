namespace LeadDistribution.Application.Contracts.Clients
{
	public class ClientAPIDeliveryConfigResponse
	{
		public string ApiToken { get; set; } = string.Empty;
		public string AuthHeaderName { get; set; } = "Authorization";
		public string? AuthScheme { get; set; } = "Bearer";
	}
}
