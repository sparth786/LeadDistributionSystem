using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LeadDistribution.Infrastructure.Migrations
{
	/// <inheritdoc />
	public partial class MoveClientValidationRulesToDatabase : Migration
	{
		/// <inheritdoc />
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.CreateTable(
				name: "ClientValidationPolicies",
				columns: table => new
				{
					ClientId = table.Column<int>(type: "int", nullable: false),
					RequireEmail = table.Column<bool>(type: "bit", nullable: false),
					RequirePhone = table.Column<bool>(type: "bit", nullable: false)
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_ClientValidationPolicies", x => x.ClientId);
					table.ForeignKey(
						name: "FK_ClientValidationPolicies_Clients_ClientId",
						column: x => x.ClientId,
						principalTable: "Clients",
						principalColumn: "ClientId",
						onDelete: ReferentialAction.Cascade);
				});

			migrationBuilder.CreateTable(
				name: "ClientValidationAllowedSources",
				columns: table => new
				{
					Id = table.Column<int>(type: "int", nullable: false)
						.Annotation("SqlServer:Identity", "1, 1"),
					ClientId = table.Column<int>(type: "int", nullable: false),
					Source = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_ClientValidationAllowedSources", x => x.Id);
					table.ForeignKey(
						name: "FK_ClientValidationAllowedSources_ClientValidationPolicies_ClientId",
						column: x => x.ClientId,
						principalTable: "ClientValidationPolicies",
						principalColumn: "ClientId",
						onDelete: ReferentialAction.Cascade);
				});

			migrationBuilder.CreateIndex(
				name: "IX_ClientValidationAllowedSources_ClientId_Source",
				table: "ClientValidationAllowedSources",
				columns: new[] { "ClientId", "Source" },
				unique: true);

			migrationBuilder.Sql(
				"""
                INSERT INTO [ClientValidationPolicies] ([ClientId], [RequireEmail], [RequirePhone])
                SELECT [c].[ClientId], CAST(0 AS bit), CAST(0 AS bit)
                FROM [Clients] AS [c]
                LEFT JOIN [ClientValidationPolicies] AS [p] ON [p].[ClientId] = [c].[ClientId]
                WHERE [p].[ClientId] IS NULL;
                """);
		}

		/// <inheritdoc />
		protected override void Down(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.DropTable(
				name: "ClientValidationAllowedSources");

			migrationBuilder.DropTable(
				name: "ClientValidationPolicies");
		}
	}
}
