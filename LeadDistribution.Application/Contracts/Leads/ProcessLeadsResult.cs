namespace LeadDistribution.Application.Contracts.Leads
{
	public class ProcessLeadsResult
	{
		public int AttemptedCount { get; set; }
		public int SuccessCount { get; set; }
		public int RetryScheduledCount { get; set; }
		public int FailedCount { get; set; }
	}
}
