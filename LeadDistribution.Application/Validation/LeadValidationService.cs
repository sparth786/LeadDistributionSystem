using LeadDistribution.Application.Interfaces;
using LeadDistribution.Domain.Entities;

namespace LeadDistribution.Application.Validation
{
	public class LeadValidationService : ILeadValidationService
	{
		public IReadOnlyList<string> ValidateCommon(Lead lead)
		{
			var errors = new List<string>();

			if (string.IsNullOrWhiteSpace(lead.FirstName))
			{
				errors.Add("FirstName should not be null or empty.");
			}

			if (string.IsNullOrWhiteSpace(lead.LastName))
			{
				errors.Add("LastName should not be null or empty.");
			}

			if (string.IsNullOrWhiteSpace(lead.Source))
			{
				errors.Add("Source should not be null or empty.");
			}

			if (string.IsNullOrWhiteSpace(lead.Email) && string.IsNullOrWhiteSpace(lead.Phone))
			{
				errors.Add("At least one contact field is required: Email or Phone.");
			}

			return errors;
		}

		public IReadOnlyList<string> ValidateForClient(Lead lead, Client client)
		{
			var errors = ValidateCommon(lead).ToList();
			var clientRule = client.ValidationPolicy;

			if (clientRule is null)
			{
				return errors;
			}

			if (clientRule.RequireEmail && string.IsNullOrWhiteSpace(lead.Email))
			{
				errors.Add($"Client '{client.ClientName}' requires Email.");
			}

			if (clientRule.RequirePhone && string.IsNullOrWhiteSpace(lead.Phone))
			{
				errors.Add($"Client '{client.ClientName}' requires Phone.");
			}

			if (clientRule.AllowedSources.Count > 0 &&
				!clientRule.AllowedSources.Any(x => string.Equals(x.Source, lead.Source, StringComparison.OrdinalIgnoreCase)))
			{
				errors.Add($"Client '{client.ClientName}' does not accept source '{lead.Source}'.");
			}

			return errors;
		}
	}
}
