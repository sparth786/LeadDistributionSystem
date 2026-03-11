namespace LeadDistribution.Application.Options
{
	public class LeadProcessingOptions
	{
		public const string SectionName = "LeadProcessing";

		public int MaxAttempts { get; set; } = 3;
		public int RetryDelayMinutes { get; set; } = 5;
		public int WorkerIntervalSeconds { get; set; } = 60;
	}
}
