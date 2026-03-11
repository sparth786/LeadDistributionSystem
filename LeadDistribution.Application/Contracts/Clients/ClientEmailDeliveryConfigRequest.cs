using System.ComponentModel.DataAnnotations;

namespace LeadDistribution.Application.Contracts.Clients
{
	public class ClientEmailDeliveryConfigRequest
	{
		[Required]
		public string SmtpHost { get; set; } = string.Empty;

		public int SmtpPort { get; set; }
		public bool UseSsl { get; set; }
		public string? Username { get; set; }
		public string? Password { get; set; }

		[Required]
		public string FromEmail { get; set; } = string.Empty;

		[Required]
		public string ToEmail { get; set; } = string.Empty;
	}
}
