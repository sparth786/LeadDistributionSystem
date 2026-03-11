using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LeadDistribution.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddClientApiDeliveryConfigAndSeedApiClient : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ClientAPIDeliveryConfigs",
                columns: table => new
                {
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    ApiToken = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    AuthHeaderName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AuthScheme = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientAPIDeliveryConfigs", x => x.ClientId);
                    table.ForeignKey(
                        name: "FK_ClientAPIDeliveryConfigs_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "ClientId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Clients",
                columns: new[] { "ClientId", "ClientName", "DeliveryMethod", "Endpoint", "Format" },
                values: new object[] { 100, "API QA Client", "API", "https://api.test.local/leads", "JSON" });

            migrationBuilder.InsertData(
                table: "ClientAPIDeliveryConfigs",
                columns: new[] { "ClientId", "ApiToken", "AuthHeaderName", "AuthScheme" },
                values: new object[] { 100, "qa-api-token", "Authorization", "Bearer" });

            migrationBuilder.InsertData(
                table: "ClientValidationPolicies",
                columns: new[] { "ClientId", "RequireEmail", "RequirePhone" },
                values: new object[] { 100, true, false });

            migrationBuilder.InsertData(
                table: "ClientValidationAllowedSources",
                columns: new[] { "Id", "ClientId", "Source" },
                values: new object[,]
                {
                    { 1001, 100, "Web" },
                    { 1002, 100, "Organic" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClientAPIDeliveryConfigs");

            migrationBuilder.DeleteData(
                table: "ClientValidationAllowedSources",
                keyColumn: "Id",
                keyValue: 1001);

            migrationBuilder.DeleteData(
                table: "ClientValidationAllowedSources",
                keyColumn: "Id",
                keyValue: 1002);

            migrationBuilder.DeleteData(
                table: "ClientValidationPolicies",
                keyColumn: "ClientId",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "ClientId",
                keyValue: 100);
        }
    }
}
