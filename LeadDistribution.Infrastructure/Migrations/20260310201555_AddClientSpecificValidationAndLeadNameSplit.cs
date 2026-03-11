using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LeadDistribution.Infrastructure.Migrations
{
	/// <inheritdoc />
	public partial class AddClientSpecificValidationAndLeadNameSplit : Migration
	{
		/// <inheritdoc />
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.DropColumn(
				name: "Name",
				table: "Leads");

			migrationBuilder.AlterColumn<string>(
				name: "Source",
				table: "Leads",
				type: "nvarchar(100)",
				maxLength: 100,
				nullable: false,
				oldClrType: typeof(string),
				oldType: "nvarchar(max)");

			migrationBuilder.AlterColumn<string>(
				name: "Phone",
				table: "Leads",
				type: "nvarchar(50)",
				maxLength: 50,
				nullable: false,
				oldClrType: typeof(string),
				oldType: "nvarchar(max)");

			migrationBuilder.AlterColumn<string>(
				name: "Email",
				table: "Leads",
				type: "nvarchar(256)",
				maxLength: 256,
				nullable: false,
				oldClrType: typeof(string),
				oldType: "nvarchar(max)");

			migrationBuilder.AddColumn<string>(
				name: "FirstName",
				table: "Leads",
				type: "nvarchar(100)",
				maxLength: 100,
				nullable: false,
				defaultValue: "");

			migrationBuilder.AddColumn<string>(
				name: "LastName",
				table: "Leads",
				type: "nvarchar(100)",
				maxLength: 100,
				nullable: false,
				defaultValue: "");

			migrationBuilder.AlterColumn<string>(
				name: "Format",
				table: "Clients",
				type: "nvarchar(20)",
				maxLength: 20,
				nullable: false,
				oldClrType: typeof(string),
				oldType: "nvarchar(max)");

			migrationBuilder.AlterColumn<string>(
				name: "DeliveryMethod",
				table: "Clients",
				type: "nvarchar(50)",
				maxLength: 50,
				nullable: false,
				oldClrType: typeof(string),
				oldType: "nvarchar(max)");

			migrationBuilder.AlterColumn<string>(
				name: "ClientName",
				table: "Clients",
				type: "nvarchar(200)",
				maxLength: 200,
				nullable: false,
				oldClrType: typeof(string),
				oldType: "nvarchar(max)");

			migrationBuilder.AddColumn<string>(
				name: "Endpoint",
				table: "Clients",
				type: "nvarchar(500)",
				maxLength: 500,
				nullable: true);
		}

		/// <inheritdoc />
		protected override void Down(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.DropColumn(
				name: "FirstName",
				table: "Leads");

			migrationBuilder.DropColumn(
				name: "LastName",
				table: "Leads");

			migrationBuilder.DropColumn(
				name: "Endpoint",
				table: "Clients");

			migrationBuilder.AlterColumn<string>(
				name: "Source",
				table: "Leads",
				type: "nvarchar(max)",
				nullable: false,
				oldClrType: typeof(string),
				oldType: "nvarchar(100)",
				oldMaxLength: 100);

			migrationBuilder.AlterColumn<string>(
				name: "Phone",
				table: "Leads",
				type: "nvarchar(max)",
				nullable: false,
				oldClrType: typeof(string),
				oldType: "nvarchar(50)",
				oldMaxLength: 50);

			migrationBuilder.AlterColumn<string>(
				name: "Email",
				table: "Leads",
				type: "nvarchar(max)",
				nullable: false,
				oldClrType: typeof(string),
				oldType: "nvarchar(256)",
				oldMaxLength: 256);

			migrationBuilder.AddColumn<string>(
				name: "Name",
				table: "Leads",
				type: "nvarchar(max)",
				nullable: false,
				defaultValue: "");

			migrationBuilder.AlterColumn<string>(
				name: "Format",
				table: "Clients",
				type: "nvarchar(max)",
				nullable: false,
				oldClrType: typeof(string),
				oldType: "nvarchar(20)",
				oldMaxLength: 20);

			migrationBuilder.AlterColumn<string>(
				name: "DeliveryMethod",
				table: "Clients",
				type: "nvarchar(max)",
				nullable: false,
				oldClrType: typeof(string),
				oldType: "nvarchar(50)",
				oldMaxLength: 50);

			migrationBuilder.AlterColumn<string>(
				name: "ClientName",
				table: "Clients",
				type: "nvarchar(max)",
				nullable: false,
				oldClrType: typeof(string),
				oldType: "nvarchar(200)",
				oldMaxLength: 200);
		}
	}
}
