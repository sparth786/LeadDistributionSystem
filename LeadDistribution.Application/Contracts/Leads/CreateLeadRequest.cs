using System.ComponentModel.DataAnnotations;

namespace LeadDistribution.Application.Contracts.Leads
{
	public class CreateLeadRequest
	{
		[Required]
		public string FirstName { get; set; } = string.Empty;

		[Required]
		public string LastName { get; set; } = string.Empty;

		[EmailAddress]
		public string? Email { get; set; }

		public string? Phone { get; set; }

		[Required]
		public string Source { get; set; } = string.Empty;
	}
}
