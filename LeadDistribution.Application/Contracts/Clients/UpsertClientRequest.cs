using System.ComponentModel.DataAnnotations;

namespace LeadDistribution.Application.Contracts.Clients
{
	public class UpsertClientRequest
	{
		[Required]
		public string ClientName { get; set; } = string.Empty;

		[Required]
		public string DeliveryMethod { get; set; } = string.Empty;

		[Required]
		public string Format { get; set; } = string.Empty;

		public string? Endpoint { get; set; }
		public ClientValidationPolicyRequest? ValidationPolicy { get; set; }
		public ClientBlobDeliveryConfigRequest? BlobDeliveryConfig { get; set; }
		public ClientEmailDeliveryConfigRequest? EmailDeliveryConfig { get; set; }
		public ClientSftpDeliveryConfigRequest? SftpDeliveryConfig { get; set; }
		public ClientAPIDeliveryConfigRequest? APIDeliveryConfig { get; set; }
	}
}
