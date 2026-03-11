using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using LeadDistribution.Application.Interfaces;
using LeadDistribution.Domain.Entities;
using System.Text;

namespace LeadDistribution.Infrastructure.DeliveryServices
{
	public class BlobDeliveryService : IDeliveryService
	{
		public async Task SendLeadAsync(Lead lead, Client client)
		{
			var payload = DeliveryPayloadFactory.Create(lead, client);
			var config = client.BlobDeliveryConfig
				?? throw new InvalidOperationException($"Blob config missing for client '{client.ClientName}'.");

			if (string.IsNullOrWhiteSpace(config.ConnectionString) || string.IsNullOrWhiteSpace(config.ContainerName))
			{
				throw new InvalidOperationException($"Blob config is incomplete for client '{client.ClientName}'.");
			}

			var serviceClient = new BlobServiceClient(config.ConnectionString);
			var containerClient = serviceClient.GetBlobContainerClient(config.ContainerName);
			await containerClient.CreateIfNotExistsAsync();

			var prefix = string.IsNullOrWhiteSpace(config.BlobPrefix) ? string.Empty : config.BlobPrefix.Trim().Trim('/') + "/";
			var blobName = $"lead-{lead.LeadId}{payload.FileExtension}";
			var blobClient = containerClient.GetBlobClient($"{prefix}{blobName}");

			using var stream = new MemoryStream(Encoding.UTF8.GetBytes(payload.Content));
			await blobClient.UploadAsync(
				stream,
				new BlobUploadOptions
				{
					HttpHeaders = new BlobHttpHeaders { ContentType = payload.ContentType }
				});
		}
	}
}
