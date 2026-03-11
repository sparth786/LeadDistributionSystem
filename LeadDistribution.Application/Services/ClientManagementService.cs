using LeadDistribution.Application.Contracts.Clients;
using LeadDistribution.Application.Interfaces;
using LeadDistribution.Domain.Entities;

namespace LeadDistribution.Application.Services
{
	public class ClientManagementService
	{
		private readonly IClientRepository _clientRepository;
		private readonly ISecretEncryptionService _secretEncryptionService;

		public ClientManagementService(
			IClientRepository clientRepository,
			ISecretEncryptionService secretEncryptionService)
		{
			_clientRepository = clientRepository;
			_secretEncryptionService = secretEncryptionService;
		}

		public async Task<List<ClientResponse>> GetAllAsync(CancellationToken cancellationToken = default)
		{
			var clients = await _clientRepository.GetAllWithConfigsAsync(cancellationToken);
			return clients.Select(ToResponse).ToList();
		}

		public async Task<ClientResponse?> GetByIdAsync(int clientId, CancellationToken cancellationToken = default)
		{
			var client = await _clientRepository.GetByIdWithConfigsAsync(clientId, cancellationToken);
			return client is null ? null : ToResponse(client);
		}

		public async Task<ClientResponse> CreateAsync(UpsertClientRequest request, CancellationToken cancellationToken = default)
		{
			var client = new Client
			{
				ClientName = string.Empty,
				DeliveryMethod = string.Empty,
				Format = string.Empty
			};
			Apply(client, request);

			await _clientRepository.AddAsync(client, cancellationToken);
			await _clientRepository.SaveChangesAsync(cancellationToken);

			return ToResponse(client);
		}

		public async Task<ClientResponse?> UpdateAsync(int clientId, UpsertClientRequest request, CancellationToken cancellationToken = default)
		{
			var client = await _clientRepository.GetByIdWithConfigsAsync(clientId, cancellationToken);
			if (client is null)
			{
				return null;
			}

			Apply(client, request);
			await _clientRepository.SaveChangesAsync(cancellationToken);

			return ToResponse(client);
		}

		private void Apply(Client client, UpsertClientRequest request)
		{
			client.ClientName = request.ClientName.Trim();
			client.DeliveryMethod = request.DeliveryMethod.Trim();
			client.Format = request.Format.Trim();
			client.Endpoint = string.IsNullOrWhiteSpace(request.Endpoint) ? null : request.Endpoint.Trim();

			if (request.ValidationPolicy is null)
			{
				client.ValidationPolicy = null;
			}
			else
			{
				client.ValidationPolicy ??= new ClientValidationPolicy();
				client.ValidationPolicy.RequireEmail = request.ValidationPolicy.RequireEmail;
				client.ValidationPolicy.RequirePhone = request.ValidationPolicy.RequirePhone;

				client.ValidationPolicy.AllowedSources.Clear();
				foreach (var source in request.ValidationPolicy.AllowedSources
					.Where(x => !string.IsNullOrWhiteSpace(x))
					.Select(x => x.Trim())
					.Distinct(StringComparer.OrdinalIgnoreCase))
				{
					client.ValidationPolicy.AllowedSources.Add(new ClientValidationAllowedSource
					{
						Source = source
					});
				}
			}

			if (request.BlobDeliveryConfig is null)
			{
				client.BlobDeliveryConfig = null;
			}
			else
			{
				client.BlobDeliveryConfig ??= new ClientBlobDeliveryConfig
				{
					ConnectionString = string.Empty,
					ContainerName = string.Empty
				};
				client.BlobDeliveryConfig.ConnectionString = request.BlobDeliveryConfig.ConnectionString.Trim();
				client.BlobDeliveryConfig.ContainerName = request.BlobDeliveryConfig.ContainerName.Trim();
				client.BlobDeliveryConfig.BlobPrefix = string.IsNullOrWhiteSpace(request.BlobDeliveryConfig.BlobPrefix)
					? null
					: request.BlobDeliveryConfig.BlobPrefix.Trim();
			}

			if (request.EmailDeliveryConfig is null)
			{
				client.EmailDeliveryConfig = null;
			}
			else
			{
				client.EmailDeliveryConfig ??= new ClientEmailDeliveryConfig
				{
					SmtpHost = string.Empty,
					FromEmail = string.Empty,
					ToEmail = string.Empty
				};
				client.EmailDeliveryConfig.SmtpHost = request.EmailDeliveryConfig.SmtpHost.Trim();
				client.EmailDeliveryConfig.SmtpPort = request.EmailDeliveryConfig.SmtpPort;
				client.EmailDeliveryConfig.UseSsl = request.EmailDeliveryConfig.UseSsl;
				client.EmailDeliveryConfig.Username = string.IsNullOrWhiteSpace(request.EmailDeliveryConfig.Username)
					? null
					: request.EmailDeliveryConfig.Username.Trim();
				client.EmailDeliveryConfig.Password = string.IsNullOrWhiteSpace(request.EmailDeliveryConfig.Password)
					? null
					: _secretEncryptionService.Protect(request.EmailDeliveryConfig.Password);
				client.EmailDeliveryConfig.FromEmail = request.EmailDeliveryConfig.FromEmail.Trim();
				client.EmailDeliveryConfig.ToEmail = request.EmailDeliveryConfig.ToEmail.Trim();
			}

			if (request.SftpDeliveryConfig is null)
			{
				client.SftpDeliveryConfig = null;
			}
			else
			{
				client.SftpDeliveryConfig ??= new ClientSftpDeliveryConfig
				{
					Host = string.Empty,
					Username = string.Empty,
					Password = string.Empty,
					RemotePath = string.Empty
				};
				client.SftpDeliveryConfig.Host = request.SftpDeliveryConfig.Host.Trim();
				client.SftpDeliveryConfig.Port = request.SftpDeliveryConfig.Port;
				client.SftpDeliveryConfig.Username = request.SftpDeliveryConfig.Username.Trim();
				client.SftpDeliveryConfig.Password = _secretEncryptionService.Protect(request.SftpDeliveryConfig.Password);
				client.SftpDeliveryConfig.RemotePath = request.SftpDeliveryConfig.RemotePath.Trim();
			}

			if (request.APIDeliveryConfig is null)
			{
				client.APIDeliveryConfig = null;
			}
			else
			{
				client.APIDeliveryConfig ??= new ClientAPIDeliveryConfig
				{
					ApiToken = string.Empty,
					AuthHeaderName = "Authorization"
				};
				client.APIDeliveryConfig.ApiToken = _secretEncryptionService.Protect(request.APIDeliveryConfig.ApiToken.Trim());
				client.APIDeliveryConfig.AuthHeaderName = request.APIDeliveryConfig.AuthHeaderName.Trim();
				client.APIDeliveryConfig.AuthScheme = string.IsNullOrWhiteSpace(request.APIDeliveryConfig.AuthScheme)
					? null
					: request.APIDeliveryConfig.AuthScheme.Trim();
			}
		}

		private ClientResponse ToResponse(Client client)
		{
			return new ClientResponse
			{
				ClientId = client.ClientId,
				ClientName = client.ClientName,
				DeliveryMethod = client.DeliveryMethod,
				Format = client.Format,
				Endpoint = client.Endpoint,
				ValidationPolicy = client.ValidationPolicy is null
					? null
					: new ClientValidationPolicyResponse
					{
						RequireEmail = client.ValidationPolicy.RequireEmail,
						RequirePhone = client.ValidationPolicy.RequirePhone,
						AllowedSources = client.ValidationPolicy.AllowedSources
							.Select(x => x.Source)
							.ToList()
					},
				BlobDeliveryConfig = client.BlobDeliveryConfig is null
					? null
					: new ClientBlobDeliveryConfigResponse
					{
						ConnectionString = client.BlobDeliveryConfig.ConnectionString,
						ContainerName = client.BlobDeliveryConfig.ContainerName,
						BlobPrefix = client.BlobDeliveryConfig.BlobPrefix
					},
				EmailDeliveryConfig = client.EmailDeliveryConfig is null
					? null
					: new ClientEmailDeliveryConfigResponse
					{
						SmtpHost = client.EmailDeliveryConfig.SmtpHost,
						SmtpPort = client.EmailDeliveryConfig.SmtpPort,
						UseSsl = client.EmailDeliveryConfig.UseSsl,
						Username = client.EmailDeliveryConfig.Username,
						Password = string.IsNullOrWhiteSpace(client.EmailDeliveryConfig.Password)
							? client.EmailDeliveryConfig.Password
							: _secretEncryptionService.Unprotect(client.EmailDeliveryConfig.Password),
						FromEmail = client.EmailDeliveryConfig.FromEmail,
						ToEmail = client.EmailDeliveryConfig.ToEmail
					},
				SftpDeliveryConfig = client.SftpDeliveryConfig is null
					? null
					: new ClientSftpDeliveryConfigResponse
					{
						Host = client.SftpDeliveryConfig.Host,
						Port = client.SftpDeliveryConfig.Port,
						Username = client.SftpDeliveryConfig.Username,
						Password = _secretEncryptionService.Unprotect(client.SftpDeliveryConfig.Password),
						RemotePath = client.SftpDeliveryConfig.RemotePath
					},
				APIDeliveryConfig = client.APIDeliveryConfig is null
					? null
					: new ClientAPIDeliveryConfigResponse
					{
						ApiToken = _secretEncryptionService.Unprotect(client.APIDeliveryConfig.ApiToken),
						AuthHeaderName = client.APIDeliveryConfig.AuthHeaderName,
						AuthScheme = client.APIDeliveryConfig.AuthScheme
					}
			};
		}
	}
}
