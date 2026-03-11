using LeadDistribution.Domain.Entities;

namespace LeadDistribution.Application.Interfaces
{
	public interface IDeliveryService
	{
		Task SendLeadAsync(Lead lead, Client client);
	}
}
