using LeadDistribution.Application.Interfaces;
using LeadDistribution.Domain.Entities;
using System.Text;

namespace LeadDistribution.Infrastructure.DeliveryServices
{
	public class ApiDeliveryService : IDeliveryService
	{
		private readonly HttpClient _http;

		public ApiDeliveryService(HttpClient http)
		{
			_http = http;
		}

		public async Task SendLeadAsync(Lead lead, Client client)
		{
			if (string.IsNullOrWhiteSpace(client.Endpoint))
			{
				throw new InvalidOperationException($"Client '{client.ClientName}' requires Endpoint for CRM/API delivery.");
			}

			var payload = DeliveryPayloadFactory.Create(lead, client);
			using var request = new HttpRequestMessage(HttpMethod.Post, client.Endpoint)
			{
				Content = new StringContent(payload.Content, Encoding.UTF8, payload.ContentType)
			};

			var response = await _http.SendAsync(request);
			response.EnsureSuccessStatusCode();
		}
	}
}
