using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PristupPodacima.Migrations
{
    /// <inheritdoc />
    public partial class DodajPrimaocaUZahtevIPrijavu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NazivPrimaoca",
                table: "ZahtevOrganizatora",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RacunPrimaoca",
                table: "ZahtevOrganizatora",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NazivPrimaoca",
                table: "Prijava",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RacunPrimaoca",
                table: "Prijava",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NazivPrimaoca",
                table: "ZahtevOrganizatora");

            migrationBuilder.DropColumn(
                name: "RacunPrimaoca",
                table: "ZahtevOrganizatora");

            migrationBuilder.DropColumn(
                name: "NazivPrimaoca",
                table: "Prijava");

            migrationBuilder.DropColumn(
                name: "RacunPrimaoca",
                table: "Prijava");
        }
    }
}
