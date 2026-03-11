namespace LeadDistribution.Application.Contracts.Clients
{
	public class ClientEmailDeliveryConfigResponse
	{
		public string SmtpHost { get; set; } = string.Empty;
		public int SmtpPort { get; set; }
		public bool UseSsl { get; set; }
		public string? Username { get; set; }
		public string? Password { get; set; }
		public string FromEmail { get; set; } = string.Empty;
		public string ToEmail { get; set; } = string.Empty;
	}
}
