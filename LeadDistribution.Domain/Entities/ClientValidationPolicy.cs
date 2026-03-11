namespace LeadDistribution.Domain.Entities
{
	public class ClientValidationPolicy
	{
		public int ClientId { get; set; }
		public Client Client { get; set; } = null!;

		public bool RequireEmail { get; set; }
		public bool RequirePhone { get; set; }

		public ICollection<ClientValidationAllowedSource> AllowedSources { get; set; } = new List<ClientValidationAllowedSource>();
	}
}
