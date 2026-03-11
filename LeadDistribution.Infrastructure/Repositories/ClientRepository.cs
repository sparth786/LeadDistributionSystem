using LeadDistribution.Application.Interfaces;
using LeadDistribution.Domain.Entities;
using LeadDistribution.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LeadDistribution.Infrastructure.Repositories
{
	public class ClientRepository : IClientRepository
	{
		private readonly AppDbContext _context;

		public ClientRepository(AppDbContext context)
		{
			_context = context;
		}

		public async Task<List<Client>> GetActiveClientsAsync(CancellationToken cancellationToken = default)
		{
			return await _context.Clients
				.Include(x => x.ValidationPolicy)
				.ThenInclude(x => x!.AllowedSources)
				.Include(x => x.BlobDeliveryConfig)
				.Include(x => x.EmailDeliveryConfig)
				.Include(x => x.SftpDeliveryConfig)
				.Include(x => x.APIDeliveryConfig)
				.ToListAsync(cancellationToken);
		}

		public async Task<List<Client>> GetAllWithConfigsAsync(CancellationToken cancellationToken = default)
		{
			return await _context.Clients
				.Include(x => x.ValidationPolicy)
				.ThenInclude(x => x!.AllowedSources)
				.Include(x => x.BlobDeliveryConfig)
				.Include(x => x.EmailDeliveryConfig)
				.Include(x => x.SftpDeliveryConfig)
				.Include(x => x.APIDeliveryConfig)
				.OrderBy(x => x.ClientId)
				.ToListAsync(cancellationToken);
		}

		public async Task<Client?> GetByIdWithConfigsAsync(int clientId, CancellationToken cancellationToken = default)
		{
			return await _context.Clients
				.Include(x => x.ValidationPolicy)
				.ThenInclude(x => x!.AllowedSources)
				.Include(x => x.BlobDeliveryConfig)
				.Include(x => x.EmailDeliveryConfig)
				.Include(x => x.SftpDeliveryConfig)
				.Include(x => x.APIDeliveryConfig)
				.FirstOrDefaultAsync(x => x.ClientId == clientId, cancellationToken);
		}

		public async Task AddAsync(Client client, CancellationToken cancellationToken = default)
		{
			await _context.Clients.AddAsync(client, cancellationToken);
		}

		public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
		{
			await _context.SaveChangesAsync(cancellationToken);
		}
	}
}
