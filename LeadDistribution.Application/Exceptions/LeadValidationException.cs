namespace LeadDistribution.Application.Exceptions
{
	public class LeadValidationException : Exception
	{
		public LeadValidationException(IReadOnlyList<string> errors)
			: base(string.Join("; ", errors))
		{
			Errors = errors;
		}

		public IReadOnlyList<string> Errors { get; }
	}
}
