namespace LeadDistribution.Domain.Entities
{
	public class ClientValidationAllowedSource
	{
		public int Id { get; set; }
		public int ClientId { get; set; }
		public ClientValidationPolicy Policy { get; set; } = null!;
		public required string Source { get; set; }
	}
}
