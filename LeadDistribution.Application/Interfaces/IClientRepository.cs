using LeadDistribution.Domain.Entities;

namespace LeadDistribution.Application.Interfaces
{
	public interface IClientRepository
	{
		Task<List<Client>> GetActiveClientsAsync(CancellationToken cancellationToken = default);
		Task<List<Client>> GetAllWithConfigsAsync(CancellationToken cancellationToken = default);
		Task<Client?> GetByIdWithConfigsAsync(int clientId, CancellationToken cancellationToken = default);
		Task AddAsync(Client client, CancellationToken cancellationToken = default);
		Task SaveChangesAsync(CancellationToken cancellationToken = default);
	}
}
