namespace LeadDistribution.Application.Contracts.Clients
{
	public class ClientSftpDeliveryConfigResponse
	{
		public string Host { get; set; } = string.Empty;
		public int Port { get; set; }
		public string Username { get; set; } = string.Empty;
		public string Password { get; set; } = string.Empty;
		public string RemotePath { get; set; } = string.Empty;
	}
}
