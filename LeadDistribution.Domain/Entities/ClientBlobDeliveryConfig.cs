namespace LeadDistribution.Domain.Entities
{
	public class ClientBlobDeliveryConfig
	{
		public int ClientId { get; set; }
		public Client Client { get; set; } = null!;

		public required string ConnectionString { get; set; }
		public required string ContainerName { get; set; }
		public string? BlobPrefix { get; set; }
	}
}
