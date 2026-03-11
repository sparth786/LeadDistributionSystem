using LeadDistribution.Application.Interfaces;
using LeadDistribution.Domain.Entities;
using LeadDistribution.Infrastructure.Security;
using System.Net;
using System.Net.Mail;

namespace LeadDistribution.Infrastructure.DeliveryServices
{
	public class EmailDeliveryService : IDeliveryService
	{
		private readonly ISecretEncryptionService _secretEncryptionService;

		public EmailDeliveryService()
			: this(new NoOpSecretEncryptionService())
		{
		}

		public EmailDeliveryService(ISecretEncryptionService secretEncryptionService)
		{
			_secretEncryptionService = secretEncryptionService;
		}

		public async Task SendLeadAsync(Lead lead, Client client)
		{
			var payload = DeliveryPayloadFactory.Create(lead, client);
			var config = client.EmailDeliveryConfig
				?? throw new InvalidOperationException($"Email config missing for client '{client.ClientName}'.");

			if (string.IsNullOrWhiteSpace(config.SmtpHost) ||
				config.SmtpPort <= 0 ||
				string.IsNullOrWhiteSpace(config.FromEmail) ||
				string.IsNullOrWhiteSpace(config.ToEmail))
			{
				throw new InvalidOperationException($"Email config is incomplete for client '{client.ClientName}'.");
			}

			using var message = new MailMessage
			{
				From = new MailAddress(config.FromEmail),
				Subject = $"Lead {lead.LeadId} for {client.ClientName}",
				Body = payload.Content,
				IsBodyHtml = false
			};

			foreach (var to in config.ToEmail.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
			{
				message.To.Add(new MailAddress(to));
			}

			using var smtp = new SmtpClient(config.SmtpHost, config.SmtpPort)
			{
				EnableSsl = config.UseSsl
			};
			if (!string.IsNullOrWhiteSpace(config.Username))
			{
				var decryptedPassword = string.IsNullOrWhiteSpace(config.Password)
					? string.Empty
					: _secretEncryptionService.Unprotect(config.Password);

				smtp.Credentials = new NetworkCredential(config.Username, decryptedPassword);
			}
			await smtp.SendMailAsync(message);
		}
	}
}
