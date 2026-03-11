using LeadDistribution.Application.Interfaces;
using LeadDistribution.Domain.Entities;
using LeadDistribution.Infrastructure.Security;
using Renci.SshNet;
using System.Text;

namespace LeadDistribution.Infrastructure.DeliveryServices
{
	public class SftpDeliveryService : IDeliveryService
	{
		private readonly ISecretEncryptionService _secretEncryptionService;

		public SftpDeliveryService()
			: this(new NoOpSecretEncryptionService())
		{
		}

		public SftpDeliveryService(ISecretEncryptionService secretEncryptionService)
		{
			_secretEncryptionService = secretEncryptionService;
		}

		public Task SendLeadAsync(Lead lead, Client client)
		{
			var payload = DeliveryPayloadFactory.Create(lead, client);
			var config = client.SftpDeliveryConfig
				?? throw new InvalidOperationException($"SFTP config missing for client '{client.ClientName}'.");

			if (string.IsNullOrWhiteSpace(config.Host) ||
				config.Port <= 0 ||
				string.IsNullOrWhiteSpace(config.Username) ||
				string.IsNullOrWhiteSpace(config.Password) ||
				string.IsNullOrWhiteSpace(config.RemotePath))
			{
				throw new InvalidOperationException($"SFTP config is incomplete for client '{client.ClientName}'.");
			}

			var fileName = $"lead-{lead.LeadId}{payload.FileExtension}";
			var remotePath = config.RemotePath.TrimEnd('/') + "/" + fileName;
			var decryptedPassword = _secretEncryptionService.Unprotect(config.Password);

			using var sftp = new SftpClient(config.Host, config.Port, config.Username, decryptedPassword);
			sftp.Connect();
			using var stream = new MemoryStream(Encoding.UTF8.GetBytes(payload.Content));
			sftp.UploadFile(stream, remotePath, true);
			sftp.Disconnect();
			return Task.CompletedTask;
		}
	}
}
