using LeadDistribution.Domain.Entities;

namespace LeadDistribution.Application.Interfaces
{
	public interface ILeadRepository
	{
		Task AddLeadAsync(Lead lead, CancellationToken cancellationToken = default);
		Task<List<LeadClient>> GetProcessableLeadClientsAsync(DateTime utcNow, CancellationToken cancellationToken = default);
		Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
	}
}
