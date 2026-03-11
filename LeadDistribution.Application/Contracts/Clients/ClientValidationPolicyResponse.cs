namespace LeadDistribution.Application.Contracts.Clients
{
	public class ClientValidationPolicyResponse
	{
		public bool RequireEmail { get; set; }
		public bool RequirePhone { get; set; }
		public List<string> AllowedSources { get; set; } = new();
	}
}
