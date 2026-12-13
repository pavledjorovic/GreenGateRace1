using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PristupPodacima.Migrations
{
    /// <inheritdoc />
    public partial class DodajCenovnePeriode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EarlyBirdKotizacija",
                table: "Kategorija");

            migrationBuilder.DropColumn(
                name: "EarlyBirdRok",
                table: "Kategorija");

            migrationBuilder.CreateTable(
                name: "CenovniPeriod",
                columns: table => new
                {
                    CenovniPeriodID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DatumOd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DatumDo = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Cena = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    KategorijaID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CenovniPeriod", x => x.CenovniPeriodID);
                    table.ForeignKey(
                        name: "FK_CenovniPeriod_Kategorija_KategorijaID",
                        column: x => x.KategorijaID,
                        principalTable: "Kategorija",
                        principalColumn: "KategorijaID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CenovniPeriod_KategorijaID",
                table: "CenovniPeriod",
                column: "KategorijaID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CenovniPeriod");

            migrationBuilder.AddColumn<decimal>(
                name: "EarlyBirdKotizacija",
                table: "Kategorija",
                type: "decimal(10,2)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EarlyBirdRok",
                table: "Kategorija",
                type: "datetime2",
                nullable: true);
        }
    }
}
