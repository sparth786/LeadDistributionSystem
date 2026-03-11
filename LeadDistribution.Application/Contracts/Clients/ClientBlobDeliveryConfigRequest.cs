using System.ComponentModel.DataAnnotations;

namespace LeadDistribution.Application.Contracts.Clients
{
	public class ClientBlobDeliveryConfigRequest
	{
		[Required]
		public string ConnectionString { get; set; } = string.Empty;

		[Required]
		public string ContainerName { get; set; } = string.Empty;

		public string? BlobPrefix { get; set; }
	}
}
