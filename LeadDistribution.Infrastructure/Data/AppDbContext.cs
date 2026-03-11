using LeadDistribution.Domain.Constants;
using LeadDistribution.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LeadDistribution.Infrastructure.Data
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options)
		: base(options)
		{
		}

		public DbSet<Lead> Leads { get; set; }
		public DbSet<Client> Clients { get; set; }
		public DbSet<LeadClient> LeadClients { get; set; }
		public DbSet<ClientValidationPolicy> ClientValidationPolicies { get; set; }
		public DbSet<ClientValidationAllowedSource> ClientValidationAllowedSources { get; set; }
		public DbSet<ClientBlobDeliveryConfig> ClientBlobDeliveryConfigs { get; set; }
		public DbSet<ClientEmailDeliveryConfig> ClientEmailDeliveryConfigs { get; set; }
		public DbSet<ClientSftpDeliveryConfig> ClientSftpDeliveryConfigs { get; set; }
		public DbSet<ClientAPIDeliveryConfig> ClientAPIDeliveryConfigs { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Lead>()
				.Property(x => x.FirstName)
				.HasMaxLength(100)
				.IsRequired();

			modelBuilder.Entity<Lead>()
				.Property(x => x.LastName)
				.HasMaxLength(100)
				.IsRequired();

			modelBuilder.Entity<Lead>()
				.Property(x => x.Email)
				.HasMaxLength(256);

			modelBuilder.Entity<Lead>()
				.Property(x => x.Phone)
				.HasMaxLength(50);

			modelBuilder.Entity<Lead>()
				.Property(x => x.Source)
				.HasMaxLength(100)
				.IsRequired();

			modelBuilder.Entity<Client>()
				.Property(x => x.ClientName)
				.HasMaxLength(200)
				.IsRequired();

			modelBuilder.Entity<Client>()
				.Property(x => x.DeliveryMethod)
				.HasMaxLength(50)
				.IsRequired();

			modelBuilder.Entity<Client>()
				.Property(x => x.Format)
				.HasMaxLength(20)
				.IsRequired();

			modelBuilder.Entity<Client>()
				.Property(x => x.Endpoint)
				.HasMaxLength(500);

			modelBuilder.Entity<Client>()
				.HasOne(x => x.ValidationPolicy)
				.WithOne(x => x.Client)
				.HasForeignKey<ClientValidationPolicy>(x => x.ClientId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<ClientValidationPolicy>()
				.HasKey(x => x.ClientId);

			modelBuilder.Entity<ClientValidationPolicy>()
				.Property(x => x.ClientId)
				.ValueGeneratedNever();

			modelBuilder.Entity<ClientValidationAllowedSource>()
				.Property(x => x.Source)
				.HasMaxLength(100)
				.IsRequired();

			modelBuilder.Entity<ClientValidationPolicy>()
				.HasMany(x => x.AllowedSources)
				.WithOne(x => x.Policy)
				.HasForeignKey(x => x.ClientId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<ClientValidationAllowedSource>()
				.HasIndex(x => new { x.ClientId, x.Source })
				.IsUnique();

			modelBuilder.Entity<Client>()
				.HasOne(x => x.BlobDeliveryConfig)
				.WithOne(x => x.Client)
				.HasForeignKey<ClientBlobDeliveryConfig>(x => x.ClientId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<ClientBlobDeliveryConfig>()
				.HasKey(x => x.ClientId);

			modelBuilder.Entity<ClientBlobDeliveryConfig>()
				.Property(x => x.ClientId)
				.ValueGeneratedNever();

			modelBuilder.Entity<ClientBlobDeliveryConfig>()
				.Property(x => x.ConnectionString)
				.HasMaxLength(2000)
				.IsRequired();

			modelBuilder.Entity<ClientBlobDeliveryConfig>()
				.Property(x => x.ContainerName)
				.HasMaxLength(200)
				.IsRequired();

			modelBuilder.Entity<ClientBlobDeliveryConfig>()
				.Property(x => x.BlobPrefix)
				.HasMaxLength(200);

			modelBuilder.Entity<Client>()
				.HasOne(x => x.EmailDeliveryConfig)
				.WithOne(x => x.Client)
				.HasForeignKey<ClientEmailDeliveryConfig>(x => x.ClientId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<ClientEmailDeliveryConfig>()
				.HasKey(x => x.ClientId);

			modelBuilder.Entity<ClientEmailDeliveryConfig>()
				.Property(x => x.ClientId)
				.ValueGeneratedNever();

			modelBuilder.Entity<ClientEmailDeliveryConfig>()
				.Property(x => x.SmtpHost)
				.HasMaxLength(200)
				.IsRequired();

			modelBuilder.Entity<ClientEmailDeliveryConfig>()
				.Property(x => x.Username)
				.HasMaxLength(200);

			modelBuilder.Entity<ClientEmailDeliveryConfig>()
				.Property(x => x.Password)
				.HasMaxLength(500);

			modelBuilder.Entity<ClientEmailDeliveryConfig>()
				.Property(x => x.FromEmail)
				.HasMaxLength(320)
				.IsRequired();

			modelBuilder.Entity<ClientEmailDeliveryConfig>()
				.Property(x => x.ToEmail)
				.HasMaxLength(2000)
				.IsRequired();

			modelBuilder.Entity<Client>()
				.HasOne(x => x.SftpDeliveryConfig)
				.WithOne(x => x.Client)
				.HasForeignKey<ClientSftpDeliveryConfig>(x => x.ClientId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<ClientSftpDeliveryConfig>()
				.HasKey(x => x.ClientId);

			modelBuilder.Entity<ClientSftpDeliveryConfig>()
				.Property(x => x.ClientId)
				.ValueGeneratedNever();

			modelBuilder.Entity<ClientSftpDeliveryConfig>()
				.Property(x => x.Host)
				.HasMaxLength(200)
				.IsRequired();

			modelBuilder.Entity<ClientSftpDeliveryConfig>()
				.Property(x => x.Username)
				.HasMaxLength(200)
				.IsRequired();

			modelBuilder.Entity<ClientSftpDeliveryConfig>()
				.Property(x => x.Password)
				.HasMaxLength(500)
				.IsRequired();

			modelBuilder.Entity<ClientSftpDeliveryConfig>()
				.Property(x => x.RemotePath)
				.HasMaxLength(1000)
				.IsRequired();

			modelBuilder.Entity<Client>()
				.HasOne(x => x.APIDeliveryConfig)
				.WithOne(x => x.Client)
				.HasForeignKey<ClientAPIDeliveryConfig>(x => x.ClientId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<ClientAPIDeliveryConfig>()
				.HasKey(x => x.ClientId);

			modelBuilder.Entity<ClientAPIDeliveryConfig>()
				.Property(x => x.ClientId)
				.ValueGeneratedNever();

			modelBuilder.Entity<ClientAPIDeliveryConfig>()
				.Property(x => x.ApiToken)
				.HasMaxLength(1000)
				.IsRequired();

			modelBuilder.Entity<ClientAPIDeliveryConfig>()
				.Property(x => x.AuthHeaderName)
				.HasMaxLength(100)
				.IsRequired();

			modelBuilder.Entity<ClientAPIDeliveryConfig>()
				.Property(x => x.AuthScheme)
				.HasMaxLength(50);

			modelBuilder.Entity<Client>().HasData(
				new Client
				{
					ClientId = 1,
					ClientName = "Email QA Client",
					DeliveryMethod = "EMAIL",
					Format = "JSON",
					Endpoint = null
				},
				new Client
				{
					ClientId = 2,
					ClientName = "Blob QA Client",
					DeliveryMethod = "BLOB",
					Format = "CSV",
					Endpoint = null
				},
				new Client
				{
					ClientId = 3,
					ClientName = "SFTP QA Client",
					DeliveryMethod = "SFTP",
					Format = "XML",
					Endpoint = null
				},
				new Client
				{
					ClientId = 100,
					ClientName = "API QA Client",
					DeliveryMethod = "API",
					Format = "JSON",
					Endpoint = "https://api.test.local/leads"
				});

			modelBuilder.Entity<ClientValidationPolicy>().HasData(
				new ClientValidationPolicy
				{
					ClientId = 1,
					RequireEmail = true,
					RequirePhone = false
				},
				new ClientValidationPolicy
				{
					ClientId = 2,
					RequireEmail = false,
					RequirePhone = true
				},
				new ClientValidationPolicy
				{
					ClientId = 3,
					RequireEmail = true,
					RequirePhone = true
				},
				new ClientValidationPolicy
				{
					ClientId = 100,
					RequireEmail = true,
					RequirePhone = false
				});

			modelBuilder.Entity<ClientValidationAllowedSource>().HasData(
				new ClientValidationAllowedSource { Id = 1, ClientId = 1, Source = "Web" },
				new ClientValidationAllowedSource { Id = 2, ClientId = 1, Source = "GoogleAds" },
				new ClientValidationAllowedSource { Id = 3, ClientId = 2, Source = "FacebookAds" },
				new ClientValidationAllowedSource { Id = 4, ClientId = 2, Source = "PartnerReferral" },
				new ClientValidationAllowedSource { Id = 5, ClientId = 3, Source = "Web" },
				new ClientValidationAllowedSource { Id = 6, ClientId = 3, Source = "Organic" },
				new ClientValidationAllowedSource { Id = 1001, ClientId = 100, Source = "Web" },
				new ClientValidationAllowedSource { Id = 1002, ClientId = 100, Source = "Organic" });

			modelBuilder.Entity<ClientEmailDeliveryConfig>().HasData(
				new ClientEmailDeliveryConfig
				{
					ClientId = 1,
					SmtpHost = "smtp.test.local",
					SmtpPort = 2525,
					UseSsl = false,
					Username = "qa-user",
					Password = "enc:v1:JaD1xDlm0QWv57G8A1p1Pw==:foAOvPM7vfuaL59owZ5j6Q==",
					FromEmail = "leads@test.local",
					ToEmail = "client-email@test.local"
				});

			modelBuilder.Entity<ClientBlobDeliveryConfig>().HasData(
				new ClientBlobDeliveryConfig
				{
					ClientId = 2,
					ConnectionString = "UseDevelopmentStorage=true",
					ContainerName = "leads",
					BlobPrefix = "qa"
				});

			modelBuilder.Entity<ClientSftpDeliveryConfig>().HasData(
				new ClientSftpDeliveryConfig
				{
					ClientId = 3,
					Host = "127.0.0.1",
					Port = 22,
					Username = "qa-user",
					Password = "enc:v1:JaD1xDlm0QWv57G8A1p1Pw==:foAOvPM7vfuaL59owZ5j6Q==",
					RemotePath = "/incoming/leads"
				});

			modelBuilder.Entity<ClientAPIDeliveryConfig>().HasData(
				new ClientAPIDeliveryConfig
				{
					ClientId = 100,
					ApiToken = "enc:v1:8FI/C5dozplZLpv8WA0d9w==:IBP5UdS6vvvRKbGygqbPvQ==",
					AuthHeaderName = "Authorization",
					AuthScheme = "Bearer"
				});

			modelBuilder.Entity<LeadClient>()
				.HasOne(lc => lc.Lead)
				.WithMany(l => l.LeadClients)
				.HasForeignKey(lc => lc.LeadId);

			modelBuilder.Entity<LeadClient>()
				.HasOne(lc => lc.Client)
				.WithMany(c => c.LeadClients)
				.HasForeignKey(lc => lc.ClientId);

			modelBuilder.Entity<LeadClient>()
				.Property(lc => lc.Status)
				.HasMaxLength(32)
				.IsRequired();

			modelBuilder.Entity<LeadClient>()
				.Property(lc => lc.LastError)
				.HasMaxLength(1000);

			modelBuilder.Entity<LeadClient>()
				.ToTable(t => t.HasCheckConstraint(
					"CK_LeadClients_Status",
					$"[Status] IN ('{LeadClientStatuses.Pending}', '{LeadClientStatuses.Sent}', '{LeadClientStatuses.Failed}')"));
		}
	}
}
