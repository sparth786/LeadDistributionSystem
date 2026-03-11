using LeadDistribution.Application.Interfaces;
using LeadDistribution.Application.Options;
using LeadDistribution.Application.Services;
using LeadDistribution.Application.Validation;
using LeadDistribution.Infrastructure.DeliveryServices;
using LeadDistribution.Infrastructure.Factories;
using LeadDistribution.Infrastructure.Repositories;
using LeadDistribution.Infrastructure.Security;

namespace LeadDistribution.API.DependencyInjection
{
	public static class ServiceCollectionExtensions
	{
		public static IServiceCollection AddLeadDistributionServices(this IServiceCollection services, IConfiguration configuration)
		{
			services.Configure<LeadProcessingOptions>(configuration.GetSection(LeadProcessingOptions.SectionName));

			// Application Services
			services.AddScoped<LeadProcessorService>();
			services.AddScoped<ClientManagementService>();
			services.AddScoped<ILeadValidationService, LeadValidationService>();

			// Repositories
			services.AddScoped<ILeadRepository, LeadRepository>();
			services.AddScoped<IClientRepository, ClientRepository>();

			// Factory
			services.AddScoped<IDeliveryFactory, DeliveryFactory>();
			services.AddSingleton<ISecretEncryptionService, AesSecretEncryptionService>();

			// Delivery Services
			services.AddScoped<EmailDeliveryService>();
			services.AddScoped<SftpDeliveryService>();
			services.AddScoped<BlobDeliveryService>();
			services.AddHttpClient<ApiDeliveryService>();

			return services;
		}
	}
}
