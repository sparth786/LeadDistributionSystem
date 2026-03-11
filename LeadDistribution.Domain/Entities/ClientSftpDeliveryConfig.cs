namespace LeadDistribution.Domain.Entities
{
	public class ClientSftpDeliveryConfig
	{
		public int ClientId { get; set; }
		public Client Client { get; set; } = null!;

		public required string Host { get; set; }
		public int Port { get; set; }
		public required string Username { get; set; }
		public required string Password { get; set; }
		public required string RemotePath { get; set; }
	}
}
