using LeadDistribution.Application.Interfaces;
using LeadDistribution.Domain.Entities;
using LeadDistribution.Infrastructure.Security;
using System.Net.Http.Headers;
using System.Text;

namespace LeadDistribution.Infrastructure.DeliveryServices
{
	public class ApiDeliveryService : IDeliveryService
	{
		private readonly HttpClient _http;
		private readonly ISecretEncryptionService _secretEncryptionService;

		public ApiDeliveryService(HttpClient http)
			: this(http, new NoOpSecretEncryptionService())
		{
		}

		public ApiDeliveryService(HttpClient http, ISecretEncryptionService secretEncryptionService)
		{
			_http = http;
			_secretEncryptionService = secretEncryptionService;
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

			var config = client.APIDeliveryConfig;
			if (config is null || string.IsNullOrWhiteSpace(config.ApiToken) || string.IsNullOrWhiteSpace(config.AuthHeaderName))
			{
				throw new InvalidOperationException($"Client '{client.ClientName}' requires a valid API delivery config.");
			}

			var headerName = config.AuthHeaderName.Trim();
			var token = _secretEncryptionService.Unprotect(config.ApiToken).Trim();

			if (headerName.Equals("Authorization", StringComparison.OrdinalIgnoreCase))
			{
				var scheme = string.IsNullOrWhiteSpace(config.AuthScheme) ? "Bearer" : config.AuthScheme.Trim();
				request.Headers.Authorization = new AuthenticationHeaderValue(scheme, token);
			}
			else
			{
				request.Headers.TryAddWithoutValidation(headerName, token);
			}

			var response = await _http.SendAsync(request);
			response.EnsureSuccessStatusCode();
		}
	}
}
