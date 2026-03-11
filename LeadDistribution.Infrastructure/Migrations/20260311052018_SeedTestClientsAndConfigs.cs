using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LeadDistribution.Infrastructure.Migrations
{
	/// <inheritdoc />
	public partial class SeedTestClientsAndConfigs : Migration
	{
		/// <inheritdoc />
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.InsertData(
				table: "Clients",
				columns: new[] { "ClientId", "ClientName", "DeliveryMethod", "Endpoint", "Format" },
				values: new object[,]
				{
					{ 1, "Email QA Client", "EMAIL", null, "JSON" },
					{ 2, "Blob QA Client", "BLOB", null, "CSV" },
					{ 3, "SFTP QA Client", "SFTP", null, "XML" }
				});

			migrationBuilder.InsertData(
				table: "ClientBlobDeliveryConfigs",
				columns: new[] { "ClientId", "BlobPrefix", "ConnectionString", "ContainerName" },
				values: new object[] { 2, "qa", "UseDevelopmentStorage=true", "leads" });

			migrationBuilder.InsertData(
				table: "ClientEmailDeliveryConfigs",
				columns: new[] { "ClientId", "FromEmail", "Password", "SmtpHost", "SmtpPort", "ToEmail", "UseSsl", "Username" },
				values: new object[] { 1, "leads@test.local", "qa-pass", "smtp.test.local", 2525, "client-email@test.local", false, "qa-user" });

			migrationBuilder.InsertData(
				table: "ClientSftpDeliveryConfigs",
				columns: new[] { "ClientId", "Host", "Password", "Port", "RemotePath", "Username" },
				values: new object[] { 3, "127.0.0.1", "qa-pass", 22, "/incoming/leads", "qa-user" });

			migrationBuilder.InsertData(
				table: "ClientValidationPolicies",
				columns: new[] { "ClientId", "RequireEmail", "RequirePhone" },
				values: new object[,]
				{
					{ 1, true, false },
					{ 2, false, true },
					{ 3, true, true }
				});

			migrationBuilder.InsertData(
				table: "ClientValidationAllowedSources",
				columns: new[] { "Id", "ClientId", "Source" },
				values: new object[,]
				{
					{ 1, 1, "Web" },
					{ 2, 1, "GoogleAds" },
					{ 3, 2, "FacebookAds" },
					{ 4, 2, "PartnerReferral" },
					{ 5, 3, "Web" },
					{ 6, 3, "Organic" }
				});
		}

		/// <inheritdoc />
		protected override void Down(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.DeleteData(
				table: "ClientBlobDeliveryConfigs",
				keyColumn: "ClientId",
				keyValue: 2);

			migrationBuilder.DeleteData(
				table: "ClientEmailDeliveryConfigs",
				keyColumn: "ClientId",
				keyValue: 1);

			migrationBuilder.DeleteData(
				table: "ClientSftpDeliveryConfigs",
				keyColumn: "ClientId",
				keyValue: 3);

			migrationBuilder.DeleteData(
				table: "ClientValidationAllowedSources",
				keyColumn: "Id",
				keyValue: 1);

			migrationBuilder.DeleteData(
				table: "ClientValidationAllowedSources",
				keyColumn: "Id",
				keyValue: 2);

			migrationBuilder.DeleteData(
				table: "ClientValidationAllowedSources",
				keyColumn: "Id",
				keyValue: 3);

			migrationBuilder.DeleteData(
				table: "ClientValidationAllowedSources",
				keyColumn: "Id",
				keyValue: 4);

			migrationBuilder.DeleteData(
				table: "ClientValidationAllowedSources",
				keyColumn: "Id",
				keyValue: 5);

			migrationBuilder.DeleteData(
				table: "ClientValidationAllowedSources",
				keyColumn: "Id",
				keyValue: 6);

			migrationBuilder.DeleteData(
				table: "ClientValidationPolicies",
				keyColumn: "ClientId",
				keyValue: 1);

			migrationBuilder.DeleteData(
				table: "ClientValidationPolicies",
				keyColumn: "ClientId",
				keyValue: 2);

			migrationBuilder.DeleteData(
				table: "ClientValidationPolicies",
				keyColumn: "ClientId",
				keyValue: 3);

			migrationBuilder.DeleteData(
				table: "Clients",
				keyColumn: "ClientId",
				keyValue: 1);

			migrationBuilder.DeleteData(
				table: "Clients",
				keyColumn: "ClientId",
				keyValue: 2);

			migrationBuilder.DeleteData(
				table: "Clients",
				keyColumn: "ClientId",
				keyValue: 3);
		}
	}
}
