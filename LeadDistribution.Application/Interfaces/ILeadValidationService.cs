using LeadDistribution.Domain.Entities;

namespace LeadDistribution.Application.Interfaces
{
	public interface ILeadValidationService
	{
		IReadOnlyList<string> ValidateCommon(Lead lead);
		IReadOnlyList<string> ValidateForClient(Lead lead, Client client);
	}
}
