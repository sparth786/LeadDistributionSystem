using LeadDistribution.Domain.Entities;
using LeadDistribution.Infrastructure.DeliveryServices;

namespace LeadDistribution.Application.Tests;

public class DeliveryConfigValidationTests
{
	[Fact]
	public async Task BlobDeliveryService_Throws_WhenConfigMissing()
	{
		var service = new BlobDeliveryService();
		var lead = CreateLead();
		var client = CreateClient("BLOB", "JSON");

		var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => service.SendLeadAsync(lead, client));
		Assert.Contains("Blob config missing", ex.Message);
	}

	[Fact]
	public async Task EmailDeliveryService_Throws_WhenConfigIncomplete()
	{
		var service = new EmailDeliveryService();
		var lead = CreateLead();
		var client = CreateClient("EMAIL", "JSON");
		client.EmailDeliveryConfig = new ClientEmailDeliveryConfig
		{
			ClientId = client.ClientId,
			SmtpHost = "",
			SmtpPort = 0,
			FromEmail = "",
			ToEmail = ""
		};

		var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => service.SendLeadAsync(lead, client));
		Assert.Contains("Email config is incomplete", ex.Message);
	}

	[Fact]
	public async Task SftpDeliveryService_Throws_WhenConfigMissing()
	{
		var service = new SftpDeliveryService();
		var lead = CreateLead();
		var client = CreateClient("SFTP", "XML");

		var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => service.SendLeadAsync(lead, client));
		Assert.Contains("SFTP config missing", ex.Message);
	}

	private static Lead CreateLead()
	{
		return new Lead
		{
			LeadId = 10,
			FirstName = "Jane",
			LastName = "Doe",
			Email = "jane@example.com",
			Phone = "111",
			Source = "Website",
			CreatedDate = DateTime.UtcNow
		};
	}

	private static Client CreateClient(string method, string format)
	{
		return new Client
		{
			ClientId = 5,
			ClientName = "ClientA",
			DeliveryMethod = method,
			Format = format
		};
	}
}
