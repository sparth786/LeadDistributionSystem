namespace LeadDistribution.Domain.Entities
{
	public class ClientEmailDeliveryConfig
	{
		public int ClientId { get; set; }
		public Client Client { get; set; } = null!;

		public required string SmtpHost { get; set; }
		public int SmtpPort { get; set; }
		public bool UseSsl { get; set; }
		public string? Username { get; set; }
		public string? Password { get; set; }
		public required string FromEmail { get; set; }
		public required string ToEmail { get; set; }
	}
}
