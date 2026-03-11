namespace LeadDistribution.Application.Validation
{
	public class LeadValidationResult
	{
		public bool IsValid => Errors.Count == 0;
		public List<string> Errors { get; } = [];
	}
}
