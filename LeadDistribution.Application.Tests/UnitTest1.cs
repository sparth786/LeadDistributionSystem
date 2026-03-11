using LeadDistribution.Application.Contracts.Leads;
using LeadDistribution.Application.Exceptions;
using LeadDistribution.Application.Interfaces;
using LeadDistribution.Application.Options;
using LeadDistribution.Application.Services;
using LeadDistribution.Application.Validation;
using LeadDistribution.Domain.Constants;
using LeadDistribution.Domain.Entities;
using LeadDistribution.Infrastructure.Data;
using LeadDistribution.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace LeadDistribution.Application.Tests;

public class LeadProcessorServiceTests
{
	[Fact]
	public async Task CreateLeadAsync_CreatesLeadAndAssignmentsForAllClients()
	{
		var clientRepo = new FakeClientRepository(
		[
			new Client { ClientId = 1, ClientName = "A", DeliveryMethod = "Email", Format = "JSON" },
			new Client { ClientId = 2, ClientName = "B", DeliveryMethod = "SFTP", Format = "XML" }
		]);
		var leadRepo = new FakeLeadRepository();
		var service = CreateService(leadRepo, clientRepo, new NoOpLeadValidationService(), new NoOpDeliveryFactory(), new LeadProcessingOptions());

		var response = await service.CreateLeadAsync(new CreateLeadRequest
		{
			FirstName = "  Jane  ",
			LastName = "  Doe  ",
			Email = "  jane@example.com  ",
			Phone = " 123 ",
			Source = "  Website "
		});

		Assert.Equal(1, response.LeadId);
		Assert.Equal(2, response.AssignedClientCount);
		Assert.Single(leadRepo.Leads);
		Assert.All(leadRepo.Leads[0].LeadClients, x => Assert.Equal(LeadClientStatuses.Pending, x.Status));
		Assert.Equal("Jane", leadRepo.Leads[0].FirstName);
		Assert.Equal("Doe", leadRepo.Leads[0].LastName);
	}

	[Fact]
	public async Task CreateLeadAsync_CreatesMappingsOnlyForValidationPassingClients()
	{
		var clientRepo = new FakeClientRepository(
		[
			new Client { ClientId = 1, ClientName = "PassClient", DeliveryMethod = "Email", Format = "JSON" },
			new Client { ClientId = 2, ClientName = "FailClient", DeliveryMethod = "SFTP", Format = "XML" }
		]);
		var leadRepo = new FakeLeadRepository();
		var service = CreateService(
			leadRepo,
			clientRepo,
			new ClientNameBasedValidationService("FailClient"),
			new NoOpDeliveryFactory(),
			new LeadProcessingOptions());

		var response = await service.CreateLeadAsync(new CreateLeadRequest
		{
			FirstName = "Jane",
			LastName = "Doe",
			Email = "jane@example.com",
			Source = "Website"
		});

		Assert.Equal(1, response.AssignedClientCount);
		Assert.Single(leadRepo.Leads[0].LeadClients);
		Assert.Equal(1, leadRepo.Leads[0].LeadClients.First().ClientId);
	}

	[Fact]
	public async Task CreateLeadAsync_AllClientsInvalid_StillCreatesLeadWithZeroAssignments()
	{
		var clientRepo = new FakeClientRepository(
		[
			new Client { ClientId = 1, ClientName = "FailOne", DeliveryMethod = "Email", Format = "JSON" },
			new Client { ClientId = 2, ClientName = "FailTwo", DeliveryMethod = "SFTP", Format = "XML" }
		]);
		var leadRepo = new FakeLeadRepository();
		var service = CreateService(
			leadRepo,
			clientRepo,
			new StaticLeadValidationServiceForClient(["client-specific failure"]),
			new NoOpDeliveryFactory(),
			new LeadProcessingOptions());

		var response = await service.CreateLeadAsync(new CreateLeadRequest
		{
			FirstName = "Jane",
			LastName = "Doe",
			Phone = "123",
			Source = "Website"
		});

		Assert.Equal(0, response.AssignedClientCount);
		Assert.Empty(leadRepo.Leads[0].LeadClients);
	}

	[Fact]
	public async Task CreateLeadAsync_ThrowsWhenCommonValidationFails()
	{
		var leadRepo = new FakeLeadRepository();
		var service = CreateService(
			leadRepo,
			new FakeClientRepository([]),
			new StaticLeadValidationService(["FirstName should not be null or empty."]),
			new NoOpDeliveryFactory(),
			new LeadProcessingOptions());

		await Assert.ThrowsAsync<LeadValidationException>(() => service.CreateLeadAsync(new CreateLeadRequest
		{
			FirstName = "",
			LastName = "Doe",
			Source = "Website"
		}));
	}

	[Fact]
	public async Task ProcessLeadsAsync_SuccessMarksMappingAsSent()
	{
		var mapping = BuildMapping();
		var leadRepo = new FakeLeadRepository([mapping]);
		var service = CreateService(
			leadRepo,
			new FakeClientRepository([]),
			new NoOpLeadValidationService(),
			new StaticDeliveryFactory(new SuccessfulDeliveryService()),
			new LeadProcessingOptions { MaxAttempts = 3, RetryDelayMinutes = 5 });

		var result = await service.ProcessLeadsAsync();

		Assert.Equal(1, result.AttemptedCount);
		Assert.Equal(1, result.SuccessCount);
		Assert.Equal(LeadClientStatuses.Sent, mapping.Status);
		Assert.NotNull(mapping.SentDate);
		Assert.Null(mapping.LastError);
	}

	[Fact]
	public async Task ProcessLeadsAsync_ClientValidationFailureMarksFailed()
	{
		var mapping = BuildMapping();
		var leadRepo = new FakeLeadRepository([mapping]);
		var service = CreateService(
			leadRepo,
			new FakeClientRepository([]),
			new StaticLeadValidationServiceForClient(["Client requires phone"]),
			new StaticDeliveryFactory(new SuccessfulDeliveryService()),
			new LeadProcessingOptions { MaxAttempts = 3, RetryDelayMinutes = 5 });

		var result = await service.ProcessLeadsAsync();

		Assert.Equal(1, result.FailedCount);
		Assert.Equal(LeadClientStatuses.Failed, mapping.Status);
		Assert.Contains("Client requires phone", mapping.LastError);
	}

	[Fact]
	public async Task ProcessLeadsAsync_FailureBeforeCapSchedulesRetry()
	{
		var mapping = BuildMapping();
		var leadRepo = new FakeLeadRepository([mapping]);
		var service = CreateService(
			leadRepo,
			new FakeClientRepository([]),
			new NoOpLeadValidationService(),
			new StaticDeliveryFactory(new ThrowingDeliveryService("temp error")),
			new LeadProcessingOptions { MaxAttempts = 3, RetryDelayMinutes = 5 });

		var result = await service.ProcessLeadsAsync();

		Assert.Equal(1, result.AttemptedCount);
		Assert.Equal(1, result.RetryScheduledCount);
		Assert.Equal(LeadClientStatuses.Pending, mapping.Status);
		Assert.Equal(1, mapping.AttemptCount);
		Assert.NotNull(mapping.NextAttemptDate);
		Assert.Equal("temp error", mapping.LastError);
	}

	[Fact]
	public async Task ProcessLeadsAsync_FailureAtMaxAttemptsMarksFailed()
	{
		var mapping = BuildMapping();
		mapping.AttemptCount = 2;
		var leadRepo = new FakeLeadRepository([mapping]);
		var service = CreateService(
			leadRepo,
			new FakeClientRepository([]),
			new NoOpLeadValidationService(),
			new StaticDeliveryFactory(new ThrowingDeliveryService("fatal error")),
			new LeadProcessingOptions { MaxAttempts = 3, RetryDelayMinutes = 5 });

		var result = await service.ProcessLeadsAsync();

		Assert.Equal(1, result.FailedCount);
		Assert.Equal(LeadClientStatuses.Failed, mapping.Status);
		Assert.Null(mapping.NextAttemptDate);
		Assert.Equal(3, mapping.AttemptCount);
	}

	[Fact]
	public async Task LeadRepository_GetProcessableLeadClientsAsync_ExcludesSentAndFutureScheduled()
	{
		var options = new DbContextOptionsBuilder<AppDbContext>()
			.UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
			.Options;

		await using var context = new AppDbContext(options);

		var lead = new Lead { FirstName = "Lead", LastName = "One", Email = "lead@example.com", Phone = "123", Source = "Web", CreatedDate = DateTime.UtcNow };
		var client = new Client { ClientName = "Client", DeliveryMethod = "Email", Format = "JSON" };
		context.Leads.Add(lead);
		context.Clients.Add(client);
		await context.SaveChangesAsync();

		context.LeadClients.AddRange(
			new LeadClient { LeadId = lead.LeadId, ClientId = client.ClientId, Status = LeadClientStatuses.Pending, NextAttemptDate = DateTime.UtcNow.AddMinutes(-1) },
			new LeadClient { LeadId = lead.LeadId, ClientId = client.ClientId, Status = LeadClientStatuses.Pending, NextAttemptDate = DateTime.UtcNow.AddMinutes(10) },
			new LeadClient { LeadId = lead.LeadId, ClientId = client.ClientId, Status = LeadClientStatuses.Sent });
		await context.SaveChangesAsync();

		var repository = new LeadRepository(context);
		var results = await repository.GetProcessableLeadClientsAsync(DateTime.UtcNow);

		Assert.Single(results);
		Assert.Equal(LeadClientStatuses.Pending, results[0].Status);
	}

	[Fact]
	public void LeadValidationService_UsesClientPolicyDataFromClientEntity()
	{
		var service = new LeadValidationService();
		var lead = new Lead
		{
			FirstName = "A",
			LastName = "B",
			Email = "",
			Phone = "123",
			Source = "Website",
			CreatedDate = DateTime.UtcNow
		};
		var client = new Client
		{
			ClientId = 1,
			ClientName = "JustDial",
			DeliveryMethod = "Email",
			Format = "JSON",
			ValidationPolicy = new ClientValidationPolicy
			{
				ClientId = 1,
				RequireEmail = true,
				AllowedSources =
				[
					new ClientValidationAllowedSource { Source = "CallCenter" }
				]
			}
		};

		var errors = service.ValidateForClient(lead, client);

		Assert.Contains(errors, x => x.Contains("requires Email"));
		Assert.Contains(errors, x => x.Contains("does not accept source"));
	}

	private static LeadProcessorService CreateService(
		ILeadRepository leadRepository,
		IClientRepository clientRepository,
		ILeadValidationService validationService,
		IDeliveryFactory factory,
		LeadProcessingOptions options)
	{
		return new LeadProcessorService(
			leadRepository,
			clientRepository,
			validationService,
			factory,
			Microsoft.Extensions.Options.Options.Create(options));
	}

	private static LeadClient BuildMapping()
	{
		return new LeadClient
		{
			Id = 1,
			LeadId = 1,
			ClientId = 1,
			Status = LeadClientStatuses.Pending,
			Lead = new Lead { LeadId = 1, FirstName = "Lead", LastName = "One", Email = "lead@example.com", Phone = "123", Source = "Web", CreatedDate = DateTime.UtcNow },
			Client = new Client { ClientId = 1, ClientName = "Client", DeliveryMethod = "Email", Format = "JSON" }
		};
	}

	private sealed class FakeLeadRepository : ILeadRepository
	{
		private readonly List<LeadClient> _mappings;

		public FakeLeadRepository(List<LeadClient>? mappings = null)
		{
			_mappings = mappings ?? [];
		}

		public List<Lead> Leads { get; } = [];

		public Task AddLeadAsync(Lead lead, CancellationToken cancellationToken = default)
		{
			lead.LeadId = Leads.Count + 1;
			Leads.Add(lead);
			return Task.CompletedTask;
		}

		public Task<List<LeadClient>> GetProcessableLeadClientsAsync(DateTime utcNow, CancellationToken cancellationToken = default)
		{
			return Task.FromResult(_mappings);
		}

		public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
		{
			return Task.FromResult(1);
		}
	}

	private sealed class FakeClientRepository(List<Client> clients) : IClientRepository
	{
		public Task<List<Client>> GetActiveClientsAsync(CancellationToken cancellationToken = default)
		{
			return Task.FromResult(clients);
		}

		public Task<List<Client>> GetAllWithConfigsAsync(CancellationToken cancellationToken = default)
		{
			return Task.FromResult(clients);
		}

		public Task<Client?> GetByIdWithConfigsAsync(int clientId, CancellationToken cancellationToken = default)
		{
			return Task.FromResult(clients.FirstOrDefault(x => x.ClientId == clientId));
		}

		public Task AddAsync(Client client, CancellationToken cancellationToken = default)
		{
			clients.Add(client);
			return Task.CompletedTask;
		}

		public Task SaveChangesAsync(CancellationToken cancellationToken = default)
		{
			return Task.CompletedTask;
		}
	}

	private sealed class StaticDeliveryFactory(IDeliveryService service) : IDeliveryFactory
	{
		public IDeliveryService GetService(string method) => service;
	}

	private sealed class NoOpDeliveryFactory : IDeliveryFactory
	{
		public IDeliveryService GetService(string method) => new SuccessfulDeliveryService();
	}

	private sealed class NoOpLeadValidationService : ILeadValidationService
	{
		public IReadOnlyList<string> ValidateCommon(Lead lead) => [];
		public IReadOnlyList<string> ValidateForClient(Lead lead, Client client) => [];
	}

	private sealed class StaticLeadValidationService(IReadOnlyList<string> errors) : ILeadValidationService
	{
		public IReadOnlyList<string> ValidateCommon(Lead lead) => errors;
		public IReadOnlyList<string> ValidateForClient(Lead lead, Client client) => errors;
	}

	private sealed class StaticLeadValidationServiceForClient(IReadOnlyList<string> errors) : ILeadValidationService
	{
		public IReadOnlyList<string> ValidateCommon(Lead lead) => [];
		public IReadOnlyList<string> ValidateForClient(Lead lead, Client client) => errors;
	}

	private sealed class ClientNameBasedValidationService(string failingClientName) : ILeadValidationService
	{
		public IReadOnlyList<string> ValidateCommon(Lead lead) => [];

		public IReadOnlyList<string> ValidateForClient(Lead lead, Client client)
		{
			if (string.Equals(client.ClientName, failingClientName, StringComparison.Ordinal))
			{
				return ["validation failed"];
			}

			return [];
		}
	}

	private sealed class SuccessfulDeliveryService : IDeliveryService
	{
		public Task SendLeadAsync(Lead lead, Client client) => Task.CompletedTask;
	}

	private sealed class ThrowingDeliveryService(string message) : IDeliveryService
	{
		public Task SendLeadAsync(Lead lead, Client client)
		{
			throw new InvalidOperationException(message);
		}
	}
}
