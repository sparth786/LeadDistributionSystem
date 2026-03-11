using LeadDistribution.Application.Interfaces;
using LeadDistribution.Infrastructure.DeliveryServices;
using Microsoft.Extensions.DependencyInjection;

namespace LeadDistribution.Infrastructure.Factories
{
	public class DeliveryFactory : IDeliveryFactory
	{
		private readonly IServiceProvider _provider;

		public DeliveryFactory(IServiceProvider provider)
		{
			_provider = provider;
		}

		public IDeliveryService GetService(string method)
		{
			return method.Trim().ToUpperInvariant() switch
			{
				"EMAIL" => _provider.GetRequiredService<EmailDeliveryService>(),
				"SFTP" => _provider.GetRequiredService<SftpDeliveryService>(),
				"BLOB" => _provider.GetRequiredService<BlobDeliveryService>(),
				"API" or "CRM" => _provider.GetRequiredService<ApiDeliveryService>(),
				_ => throw new InvalidOperationException($"Invalid delivery method '{method}'.")
			};
		}
	}
}
