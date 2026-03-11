namespace LeadDistribution.Application.Contracts.Clients
{
	public class ClientBlobDeliveryConfigResponse
	{
		public string ConnectionString { get; set; } = string.Empty;
		public string ContainerName { get; set; } = string.Empty;
		public string? BlobPrefix { get; set; }
	}
}
