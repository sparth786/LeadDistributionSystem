namespace LeadDistribution.Application.Interfaces
{
	public interface ISecretEncryptionService
	{
		string Protect(string plainText);
		string Unprotect(string protectedText);
	}
}
