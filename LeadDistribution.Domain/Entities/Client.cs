namespace LeadDistribution.Domain.Entities
{
	public class Client
	{
		public int ClientId { get; set; }
		public required string ClientName { get; set; }
		public required string DeliveryMethod { get; set; }
		public required string Format { get; set; }
		public string? Endpoint { get; set; }
		public ClientValidationPolicy? ValidationPolicy { get; set; }
		public ClientBlobDeliveryConfig? BlobDeliveryConfig { get; set; }
		public ClientEmailDeliveryConfig? EmailDeliveryConfig { get; set; }
		public ClientSftpDeliveryConfig? SftpDeliveryConfig { get; set; }
		public ClientAPIDeliveryConfig? APIDeliveryConfig { get; set; }

		public ICollection<LeadClient> LeadClients { get; set; } = new List<LeadClient>();
	}
}
