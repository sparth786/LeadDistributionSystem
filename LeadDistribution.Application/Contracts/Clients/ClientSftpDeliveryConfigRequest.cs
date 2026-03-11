using System.ComponentModel.DataAnnotations;

namespace LeadDistribution.Application.Contracts.Clients
{
	public class ClientSftpDeliveryConfigRequest
	{
		[Required]
		public string Host { get; set; } = string.Empty;

		public int Port { get; set; }

		[Required]
		public string Username { get; set; } = string.Empty;

		[Required]
		public string Password { get; set; } = string.Empty;

		[Required]
		public string RemotePath { get; set; } = string.Empty;
	}
}
