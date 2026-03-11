using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LeadDistribution.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EncryptSeedDeliveryCredentials : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ClientAPIDeliveryConfigs",
                keyColumn: "ClientId",
                keyValue: 100,
                column: "ApiToken",
                value: "enc:v1:8FI/C5dozplZLpv8WA0d9w==:IBP5UdS6vvvRKbGygqbPvQ==");

            migrationBuilder.UpdateData(
                table: "ClientEmailDeliveryConfigs",
                keyColumn: "ClientId",
                keyValue: 1,
                column: "Password",
                value: "enc:v1:JaD1xDlm0QWv57G8A1p1Pw==:foAOvPM7vfuaL59owZ5j6Q==");

            migrationBuilder.UpdateData(
                table: "ClientSftpDeliveryConfigs",
                keyColumn: "ClientId",
                keyValue: 3,
                column: "Password",
                value: "enc:v1:JaD1xDlm0QWv57G8A1p1Pw==:foAOvPM7vfuaL59owZ5j6Q==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ClientAPIDeliveryConfigs",
                keyColumn: "ClientId",
                keyValue: 100,
                column: "ApiToken",
                value: "qa-api-token");

            migrationBuilder.UpdateData(
                table: "ClientEmailDeliveryConfigs",
                keyColumn: "ClientId",
                keyValue: 1,
                column: "Password",
                value: "qa-pass");

            migrationBuilder.UpdateData(
                table: "ClientSftpDeliveryConfigs",
                keyColumn: "ClientId",
                keyValue: 3,
                column: "Password",
                value: "qa-pass");
        }
    }
}
