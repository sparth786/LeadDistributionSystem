using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LeadDistribution.Infrastructure.Migrations
{
	/// <inheritdoc />
	public partial class AddClientDeliveryConfigs : Migration
	{
		/// <inheritdoc />
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.CreateTable(
				name: "ClientBlobDeliveryConfigs",
				columns: table => new
				{
					ClientId = table.Column<int>(type: "int", nullable: false),
					ConnectionString = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
					ContainerName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
					BlobPrefix = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_ClientBlobDeliveryConfigs", x => x.ClientId);
					table.ForeignKey(
						name: "FK_ClientBlobDeliveryConfigs_Clients_ClientId",
						column: x => x.ClientId,
						principalTable: "Clients",
						principalColumn: "ClientId",
						onDelete: ReferentialAction.Cascade);
				});

			migrationBuilder.CreateTable(
				name: "ClientEmailDeliveryConfigs",
				columns: table => new
				{
					ClientId = table.Column<int>(type: "int", nullable: false),
					SmtpHost = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
					SmtpPort = table.Column<int>(type: "int", nullable: false),
					UseSsl = table.Column<bool>(type: "bit", nullable: false),
					Username = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
					Password = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
					FromEmail = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: false),
					ToEmail = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false)
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_ClientEmailDeliveryConfigs", x => x.ClientId);
					table.ForeignKey(
						name: "FK_ClientEmailDeliveryConfigs_Clients_ClientId",
						column: x => x.ClientId,
						principalTable: "Clients",
						principalColumn: "ClientId",
						onDelete: ReferentialAction.Cascade);
				});

			migrationBuilder.CreateTable(
				name: "ClientSftpDeliveryConfigs",
				columns: table => new
				{
					ClientId = table.Column<int>(type: "int", nullable: false),
					Host = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
					Port = table.Column<int>(type: "int", nullable: false),
					Username = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
					Password = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
					RemotePath = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false)
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_ClientSftpDeliveryConfigs", x => x.ClientId);
					table.ForeignKey(
						name: "FK_ClientSftpDeliveryConfigs_Clients_ClientId",
						column: x => x.ClientId,
						principalTable: "Clients",
						principalColumn: "ClientId",
						onDelete: ReferentialAction.Cascade);
				});
		}

		/// <inheritdoc />
		protected override void Down(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.DropTable(
				name: "ClientBlobDeliveryConfigs");

			migrationBuilder.DropTable(
				name: "ClientEmailDeliveryConfigs");

			migrationBuilder.DropTable(
				name: "ClientSftpDeliveryConfigs");
		}
	}
}
