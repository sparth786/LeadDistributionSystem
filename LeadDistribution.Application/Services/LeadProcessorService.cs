using LeadDistribution.Application.Contracts.Leads;
using LeadDistribution.Application.Exceptions;
using LeadDistribution.Application.Interfaces;
using LeadDistribution.Application.Options;
using LeadDistribution.Domain.Constants;
using LeadDistribution.Domain.Entities;
using Microsoft.Extensions.Options;

namespace LeadDistribution.Application.Services
{
	public class LeadProcessorService
	{
		private readonly ILeadRepository _leadRepository;
		private readonly IClientRepository _clientRepository;
		private readonly ILeadValidationService _leadValidationService;
		private readonly IDeliveryFactory _factory;
		private readonly LeadProcessingOptions _options;

		public LeadProcessorService(
			ILeadRepository leadRepository,
			IClientRepository clientRepository,
			ILeadValidationService leadValidationService,
			IDeliveryFactory factory,
			IOptions<LeadProcessingOptions> options)
		{
			_leadRepository = leadRepository;
			_clientRepository = clientRepository;
			_leadValidationService = leadValidationService;
			_factory = factory;
			_options = options.Value;
		}

		public async Task<CreateLeadResponse> CreateLeadAsync(CreateLeadRequest request, CancellationToken cancellationToken = default)
		{
			var createdDate = DateTime.UtcNow;
			var lead = new Lead
			{
				FirstName = request.FirstName.Trim(),
				LastName = request.LastName.Trim(),
				Email = request.Email?.Trim() ?? string.Empty,
				Phone = request.Phone?.Trim() ?? string.Empty,
				Source = request.Source.Trim(),
				CreatedDate = createdDate
			};

			var commonErrors = _leadValidationService.ValidateCommon(lead);
			if (commonErrors.Count > 0)
			{
				throw new LeadValidationException(commonErrors);
			}

			var clients = await _clientRepository.GetActiveClientsAsync(cancellationToken);
			foreach (var client in clients)
			{
				var clientErrors = _leadValidationService.ValidateForClient(lead, client);
				if (clientErrors.Count > 0)
				{
					continue;
				}

				lead.LeadClients.Add(new LeadClient
				{
					ClientId = client.ClientId,
					Status = LeadClientStatuses.Pending,
					NextAttemptDate = createdDate
				});
			}

			await _leadRepository.AddLeadAsync(lead, cancellationToken);
			await _leadRepository.SaveChangesAsync(cancellationToken);

			return new CreateLeadResponse
			{
				LeadId = lead.LeadId,
				CreatedDate = lead.CreatedDate,
				AssignedClientCount = lead.LeadClients.Count
			};
		}

		public async Task<ProcessLeadsResult> ProcessLeadsAsync(CancellationToken cancellationToken = default)
		{
			var now = DateTime.UtcNow;
			var mappings = await _leadRepository.GetProcessableLeadClientsAsync(now, cancellationToken);
			var result = new ProcessLeadsResult
			{
				AttemptedCount = mappings.Count
			};

			var maxAttempts = Math.Max(1, _options.MaxAttempts);
			var retryDelayMinutes = Math.Max(1, _options.RetryDelayMinutes);

			foreach (var mapping in mappings)
			{
				mapping.AttemptCount++;
				mapping.LastAttemptDate = DateTime.UtcNow;

				var validationErrors = _leadValidationService.ValidateForClient(mapping.Lead, mapping.Client);
				if (validationErrors.Count > 0)
				{
					mapping.Status = LeadClientStatuses.Failed;
					mapping.NextAttemptDate = null;
					mapping.SentDate = null;
					mapping.LastError = string.Join(" | ", validationErrors);
					result.FailedCount++;
					continue;
				}

				try
				{
					var client = mapping.Client;
					var service = _factory.GetService(client.DeliveryMethod);
					await service.SendLeadAsync(mapping.Lead, client);

					mapping.Status = LeadClientStatuses.Sent;
					mapping.SentDate = DateTime.UtcNow;
					mapping.LastError = null;
					mapping.NextAttemptDate = null;
					result.SuccessCount++;
				}
				catch (Exception ex)
				{
					mapping.SentDate = null;
					mapping.LastError = ex.Message.Length <= 1000 ? ex.Message : ex.Message[..1000];

					if (mapping.AttemptCount >= maxAttempts)
					{
						mapping.Status = LeadClientStatuses.Failed;
						mapping.NextAttemptDate = null;
						result.FailedCount++;
					}
					else
					{
						mapping.Status = LeadClientStatuses.Pending;
						mapping.NextAttemptDate = DateTime.UtcNow.AddMinutes(retryDelayMinutes);
						result.RetryScheduledCount++;
					}
				}
			}

			await _leadRepository.SaveChangesAsync(cancellationToken);
			return result;
		}
	}
}
