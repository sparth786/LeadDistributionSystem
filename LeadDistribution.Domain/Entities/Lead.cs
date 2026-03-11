using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace LeadDistribution.Domain.Entities
{
	public class Lead
	{
		public int LeadId { get; set; }
		public required string FirstName { get; set; }
		public required string LastName { get; set; }
		public string Email { get; set; } = string.Empty;
		public string Phone { get; set; } = string.Empty;
		public required string Source { get; set; }
		public DateTime CreatedDate { get; set; }

		[JsonIgnore]
		[XmlIgnore]
		public ICollection<LeadClient> LeadClients { get; set; } = new List<LeadClient>();
	}
}
