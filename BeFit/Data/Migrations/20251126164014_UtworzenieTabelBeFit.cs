using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeFit.Data.Migrations
{
    public partial class UtworzenieTabelBeFit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SesjeTreningowe",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Data = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Opis = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UzytkownikId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SesjeTreningowe", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SesjeTreningowe_AspNetUsers_UzytkownikId",
                        column: x => x.UzytkownikId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TypyCwiczen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nazwa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Opis = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TypyCwiczen", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cwiczenia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IloscPowtorzen = table.Column<int>(type: "int", nullable: false),
                    Waga = table.Column<double>(type: "float", nullable: false),
                    SesjaTreningowaId = table.Column<int>(type: "int", nullable: false),
                    TypCwiczeniaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cwiczenia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cwiczenia_SesjeTreningowe_SesjaTreningowaId",
                        column: x => x.SesjaTreningowaId,
                        principalTable: "SesjeTreningowe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Cwiczenia_TypyCwiczen_TypCwiczeniaId",
                        column: x => x.TypCwiczeniaId,
                        principalTable: "TypyCwiczen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cwiczenia_SesjaTreningowaId",
                table: "Cwiczenia",
                column: "SesjaTreningowaId");

            migrationBuilder.CreateIndex(
                name: "IX_Cwiczenia_TypCwiczeniaId",
                table: "Cwiczenia",
                column: "TypCwiczeniaId");

            migrationBuilder.CreateIndex(
                name: "IX_SesjeTreningowe_UzytkownikId",
                table: "SesjeTreningowe",
                column: "UzytkownikId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cwiczenia");

            migrationBuilder.DropTable(
                name: "SesjeTreningowe");

            migrationBuilder.DropTable(
                name: "TypyCwiczen");
        }
    }
}
