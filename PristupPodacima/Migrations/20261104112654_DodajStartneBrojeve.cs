using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PristupPodacima.Migrations
{
    /// <inheritdoc />
    public partial class DodajStartneBrojeve : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Prijava_KategorijaID",
                table: "Prijava");

            migrationBuilder.AddColumn<int>(
                name: "PocetniStartniBroj",
                table: "Kategorija",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Prijava_KategorijaID_StartniBroj",
                table: "Prijava",
                columns: new[] { "KategorijaID", "StartniBroj" },
                unique: true,
                filter: "[StartniBroj] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Prijava_KategorijaID_StartniBroj",
                table: "Prijava");

            migrationBuilder.DropColumn(
                name: "PocetniStartniBroj",
                table: "Kategorija");

            migrationBuilder.CreateIndex(
                name: "IX_Prijava_KategorijaID",
                table: "Prijava",
                column: "KategorijaID");
        }
    }
}
