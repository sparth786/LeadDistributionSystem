using LeadDistribution.Domain.Constants;

namespace LeadDistribution.Domain.Entities
{
	public class LeadClient
	{
		public int Id { get; set; }

		public int LeadId { get; set; }
		public Lead Lead { get; set; } = null!;

		public int ClientId { get; set; }
		public Client Client { get; set; } = null!;

		public string Status { get; set; } = LeadClientStatuses.Pending;
		public int AttemptCount { get; set; }
		public DateTime? LastAttemptDate { get; set; }
		public string? LastError { get; set; }
		public DateTime? NextAttemptDate { get; set; }
		public DateTime? SentDate { get; set; }
	}
}
