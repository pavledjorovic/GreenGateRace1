using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PristupPodacima.Migrations
{
    /// <inheritdoc />
    public partial class JedinstvenaPrijavaPoKategoriji : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Prijava_TrkacID",
                table: "Prijava");

            migrationBuilder.CreateIndex(
                name: "IX_Prijava_TrkacID_KategorijaID",
                table: "Prijava",
                columns: new[] { "TrkacID", "KategorijaID" },
                unique: true,
                filter: "[Status] <> 2");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Prijava_TrkacID_KategorijaID",
                table: "Prijava");

            migrationBuilder.CreateIndex(
                name: "IX_Prijava_TrkacID",
                table: "Prijava",
                column: "TrkacID");
        }
    }
}
