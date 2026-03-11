namespace LeadDistribution.Application.Contracts.Leads
{
	public class CreateLeadResponse
	{
		public int LeadId { get; set; }
		public DateTime CreatedDate { get; set; }
		public int AssignedClientCount { get; set; }
	}
}
