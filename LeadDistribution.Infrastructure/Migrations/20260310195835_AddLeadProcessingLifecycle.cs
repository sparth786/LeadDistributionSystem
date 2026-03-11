using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LeadDistribution.Infrastructure.Migrations
{
	/// <inheritdoc />
	public partial class AddLeadProcessingLifecycle : Migration
	{
		/// <inheritdoc />
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.CreateTable(
				name: "Clients",
				columns: table => new
				{
					ClientId = table.Column<int>(type: "int", nullable: false)
						.Annotation("SqlServer:Identity", "1, 1"),
					ClientName = table.Column<string>(type: "nvarchar(max)", nullable: false),
					DeliveryMethod = table.Column<string>(type: "nvarchar(max)", nullable: false),
					Format = table.Column<string>(type: "nvarchar(max)", nullable: false)
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_Clients", x => x.ClientId);
				});

			migrationBuilder.CreateTable(
				name: "Leads",
				columns: table => new
				{
					LeadId = table.Column<int>(type: "int", nullable: false)
						.Annotation("SqlServer:Identity", "1, 1"),
					Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
					Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
					Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
					Source = table.Column<string>(type: "nvarchar(max)", nullable: false),
					CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_Leads", x => x.LeadId);
				});

			migrationBuilder.CreateTable(
				name: "LeadClients",
				columns: table => new
				{
					Id = table.Column<int>(type: "int", nullable: false)
						.Annotation("SqlServer:Identity", "1, 1"),
					LeadId = table.Column<int>(type: "int", nullable: false),
					ClientId = table.Column<int>(type: "int", nullable: false),
					Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
					AttemptCount = table.Column<int>(type: "int", nullable: false),
					LastAttemptDate = table.Column<DateTime>(type: "datetime2", nullable: true),
					LastError = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
					NextAttemptDate = table.Column<DateTime>(type: "datetime2", nullable: true),
					SentDate = table.Column<DateTime>(type: "datetime2", nullable: true)
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_LeadClients", x => x.Id);
					table.CheckConstraint("CK_LeadClients_Status", "[Status] IN ('Pending', 'Sent', 'Failed')");
					table.ForeignKey(
						name: "FK_LeadClients_Clients_ClientId",
						column: x => x.ClientId,
						principalTable: "Clients",
						principalColumn: "ClientId",
						onDelete: ReferentialAction.Cascade);
					table.ForeignKey(
						name: "FK_LeadClients_Leads_LeadId",
						column: x => x.LeadId,
						principalTable: "Leads",
						principalColumn: "LeadId",
						onDelete: ReferentialAction.Cascade);
				});

			migrationBuilder.CreateIndex(
				name: "IX_LeadClients_ClientId",
				table: "LeadClients",
				column: "ClientId");

			migrationBuilder.CreateIndex(
				name: "IX_LeadClients_LeadId",
				table: "LeadClients",
				column: "LeadId");
		}

		/// <inheritdoc />
		protected override void Down(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.DropTable(
				name: "LeadClients");

			migrationBuilder.DropTable(
				name: "Clients");

			migrationBuilder.DropTable(
				name: "Leads");
		}
	}
}
