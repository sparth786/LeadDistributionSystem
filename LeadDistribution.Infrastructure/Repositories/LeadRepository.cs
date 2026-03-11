using LeadDistribution.Application.Interfaces;
using LeadDistribution.Domain.Constants;
using LeadDistribution.Domain.Entities;
using LeadDistribution.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LeadDistribution.Infrastructure.Repositories
{
	public class LeadRepository : ILeadRepository
	{
		private readonly AppDbContext _context;

		public LeadRepository(AppDbContext context)
		{
			_context = context;
		}

		public async Task AddLeadAsync(Lead lead, CancellationToken cancellationToken = default)
		{
			await _context.Leads.AddAsync(lead, cancellationToken);
		}

		public async Task<List<LeadClient>> GetProcessableLeadClientsAsync(DateTime utcNow, CancellationToken cancellationToken = default)
		{
			return await _context.LeadClients
				.Include(x => x.Lead)
				.Include(x => x.Client)
				.ThenInclude(x => x.ValidationPolicy)
				.ThenInclude(x => x!.AllowedSources)
				.Include(x => x.Client)
				.ThenInclude(x => x.BlobDeliveryConfig)
				.Include(x => x.Client)
				.ThenInclude(x => x.EmailDeliveryConfig)
				.Include(x => x.Client)
				.ThenInclude(x => x.SftpDeliveryConfig)
				.Include(x => x.Client)
				.ThenInclude(x => x.APIDeliveryConfig)
				.Where(x => x.Status == LeadClientStatuses.Pending && (x.NextAttemptDate == null || x.NextAttemptDate <= utcNow))
				.ToListAsync(cancellationToken);
		}

		public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
		{
			return await _context.SaveChangesAsync(cancellationToken);
		}
	}
}
