using LeadDistribution.Domain.Entities;
using LeadDistribution.Infrastructure.DeliveryServices;
using System.Net;

namespace LeadDistribution.Application.Tests;

public class DeliveryServiceFormatTests
{
	[Fact]
	public void DeliveryPayloadFactory_Create_ReturnsJsonPayloadMetadata()
	{
		var lead = CreateLead();
		var client = CreateClient("JSON");

		var payload = DeliveryPayloadFactory.Create(lead, client);

		Assert.Equal("application/json", payload.ContentType);
		Assert.Equal(".json", payload.FileExtension);
		Assert.StartsWith("{", payload.Content.TrimStart());
	}

	[Fact]
	public void DeliveryPayloadFactory_Create_ReturnsXmlPayloadMetadata()
	{
		var lead = CreateLead();
		var client = CreateClient("XML");

		var payload = DeliveryPayloadFactory.Create(lead, client);

		Assert.Equal("application/xml", payload.ContentType);
		Assert.Equal(".xml", payload.FileExtension);
		Assert.Contains("<Lead", payload.Content);
	}

	[Fact]
	public async Task ApiDeliveryService_SendLeadAsync_UsesClientFormatForContentTypeAndBody()
	{
		var handler = new CaptureHandler();
		var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.test") };
		var service = new ApiDeliveryService(httpClient);
		var lead = CreateLead();
		var client = CreateClient("XML");
		client.Endpoint = "/ingest";

		await service.SendLeadAsync(lead, client);

		Assert.Equal(HttpMethod.Post, handler.LastMethod);
		Assert.Equal("application/xml", handler.LastContentType);
		Assert.Contains("<Lead", handler.LastBody);
	}

	[Fact]
	public async Task ApiDeliveryService_SendLeadAsync_ThrowsForUnsupportedFormat()
	{
		var handler = new CaptureHandler();
		var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.test") };
		var service = new ApiDeliveryService(httpClient);
		var lead = CreateLead();
		var client = CreateClient("CSV");
		client.Endpoint = "/ingest";

		await Assert.ThrowsAsync<ArgumentException>(() => service.SendLeadAsync(lead, client));
	}

	private static Lead CreateLead()
	{
		return new Lead
		{
			LeadId = 1,
			FirstName = "Jane",
			LastName = "Doe",
			Email = "jane@example.com",
			Phone = "123",
			Source = "Website",
			CreatedDate = DateTime.UtcNow
		};
	}

	private static Client CreateClient(string format)
	{
		return new Client
		{
			ClientId = 1,
			ClientName = "ClientA",
			DeliveryMethod = "API",
			Format = format,
			APIDeliveryConfig = new ClientAPIDeliveryConfig
			{
				ClientId = 1,
				ApiToken = "test-token",
				AuthHeaderName = "Authorization",
				AuthScheme = "Bearer"
			}
		};
	}

	private sealed class CaptureHandler : HttpMessageHandler
	{
		public HttpMethod? LastMethod { get; private set; }
		public string? LastContentType { get; private set; }
		public string LastBody { get; private set; } = string.Empty;

		protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			LastMethod = request.Method;
			LastContentType = request.Content?.Headers.ContentType?.MediaType;
			LastBody = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
			return new HttpResponseMessage(HttpStatusCode.OK);
		}
	}
}
