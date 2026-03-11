using LeadDistribution.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace LeadDistribution.Infrastructure.Security
{
	public class AesSecretEncryptionService : ISecretEncryptionService
	{
		private const string Prefix = "enc:v1:";
		private readonly byte[] _key;

		public AesSecretEncryptionService(IConfiguration configuration)
		{
			var configuredKey = configuration["Security:EncryptionKey"];
			if (string.IsNullOrWhiteSpace(configuredKey))
			{
				throw new InvalidOperationException("Security:EncryptionKey is required for credential encryption.");
			}

			_key = Convert.FromBase64String(configuredKey);
			if (_key.Length is not 16 and not 24 and not 32)
			{
				throw new InvalidOperationException("Security:EncryptionKey must decode to 16, 24, or 32 bytes.");
			}
		}

		public string Protect(string plainText)
		{
			if (string.IsNullOrEmpty(plainText))
			{
				return plainText;
			}

			if (plainText.StartsWith(Prefix, StringComparison.Ordinal))
			{
				return plainText;
			}

			using var aes = Aes.Create();
			aes.Key = _key;
			aes.GenerateIV();
			aes.Mode = CipherMode.CBC;
			aes.Padding = PaddingMode.PKCS7;

			var plainBytes = Encoding.UTF8.GetBytes(plainText);
			using var encryptor = aes.CreateEncryptor();
			var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

			return $"{Prefix}{Convert.ToBase64String(aes.IV)}:{Convert.ToBase64String(cipherBytes)}";
		}

		public string Unprotect(string protectedText)
		{
			if (string.IsNullOrEmpty(protectedText))
			{
				return protectedText;
			}

			if (!protectedText.StartsWith(Prefix, StringComparison.Ordinal))
			{
				// Backward compatibility for legacy plaintext values already in DB.
				return protectedText;
			}

			var payload = protectedText[Prefix.Length..];
			var separatorIndex = payload.IndexOf(':');
			if (separatorIndex <= 0 || separatorIndex == payload.Length - 1)
			{
				throw new InvalidOperationException("Encrypted credential payload format is invalid.");
			}

			var ivBytes = Convert.FromBase64String(payload[..separatorIndex]);
			var cipherBytes = Convert.FromBase64String(payload[(separatorIndex + 1)..]);

			using var aes = Aes.Create();
			aes.Key = _key;
			aes.IV = ivBytes;
			aes.Mode = CipherMode.CBC;
			aes.Padding = PaddingMode.PKCS7;

			using var decryptor = aes.CreateDecryptor();
			var plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
			return Encoding.UTF8.GetString(plainBytes);
		}
	}
}
