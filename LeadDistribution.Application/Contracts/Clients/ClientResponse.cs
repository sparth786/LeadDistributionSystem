namespace LeadDistribution.Application.Contracts.Clients
{
	public class ClientResponse
	{
		public int ClientId { get; set; }
		public string ClientName { get; set; } = string.Empty;
		public string DeliveryMethod { get; set; } = string.Empty;
		public string Format { get; set; } = string.Empty;
		public string? Endpoint { get; set; }
		public ClientValidationPolicyResponse? ValidationPolicy { get; set; }
		public ClientBlobDeliveryConfigResponse? BlobDeliveryConfig { get; set; }
		public ClientEmailDeliveryConfigResponse? EmailDeliveryConfig { get; set; }
		public ClientSftpDeliveryConfigResponse? SftpDeliveryConfig { get; set; }
		public ClientAPIDeliveryConfigResponse? APIDeliveryConfig { get; set; }
	}
}
