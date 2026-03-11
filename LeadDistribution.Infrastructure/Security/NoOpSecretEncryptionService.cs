using LeadDistribution.Application.Interfaces;

namespace LeadDistribution.Infrastructure.Security
{
	internal class NoOpSecretEncryptionService : ISecretEncryptionService
	{
		public string Protect(string plainText) => plainText;
		public string Unprotect(string protectedText) => protectedText;
	}
}
