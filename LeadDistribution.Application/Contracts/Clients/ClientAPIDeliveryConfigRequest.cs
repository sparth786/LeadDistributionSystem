using System.ComponentModel.DataAnnotations;

namespace LeadDistribution.Application.Contracts.Clients
{
	public class ClientAPIDeliveryConfigRequest
	{
		[Required]
		public string ApiToken { get; set; } = string.Empty;

		[Required]
		public string AuthHeaderName { get; set; } = "Authorization";

		public string? AuthScheme { get; set; } = "Bearer";
	}
}
