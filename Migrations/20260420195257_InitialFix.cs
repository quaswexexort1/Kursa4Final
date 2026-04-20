using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kursa4API.Migrations
{
    /// <inheritdoc />
    public partial class InitialFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Admin",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admin", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Chitateli",
                columns: table => new
                {
                    ChitatelId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chitateli", x => x.ChitatelId);
                });

            migrationBuilder.CreateTable(
                name: "Ekzemplyari",
                columns: table => new
                {
                    IdKniga = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kolichestvo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Nazvanie = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ekzemplyari", x => x.IdKniga);
                });

            migrationBuilder.CreateTable(
                name: "KatalogKnig",
                columns: table => new
                {
                    IdKniga = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Author = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Publisher = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Genre = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KatalogKnig", x => x.IdKniga);
                });

            migrationBuilder.CreateTable(
                name: "KnigiVNalichii",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdKniga = table.Column<int>(type: "int", nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                    Nazvanie = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KnigiVNalichii", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AbonimentnieKartochki",
                columns: table => new
                {
                    ChitatelId = table.Column<int>(type: "int", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false),
                    surname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataAbonimenta = table.Column<DateOnly>(type: "date", nullable: false),
                    DataVozvrataAbonimenta = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AbonimentnieKartochki", x => x.ChitatelId);
                    table.ForeignKey(
                        name: "FK_Chitateli_AbonimentnieKartochki",
                        column: x => x.ChitatelId,
                        principalTable: "Chitateli",
                        principalColumn: "ChitatelId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VidachaKnig",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nazvanie = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChitatelId = table.Column<int>(type: "int", nullable: false),
                    dataVidachi = table.Column<DateOnly>(type: "date", nullable: false),
                    dataVozvrata = table.Column<DateOnly>(type: "date", nullable: false),
                    idKniga = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VidachaKnig", x => x.id);
                    table.ForeignKey(
                        name: "FK_VidachaKnig_Chitateli",
                        column: x => x.ChitatelId,
                        principalTable: "Chitateli",
                        principalColumn: "ChitatelId");
                    table.ForeignKey(
                        name: "FK_VidachaKnig_KatalogKnig",
                        column: x => x.idKniga,
                        principalTable: "KatalogKnig",
                        principalColumn: "IdKniga");
                });

            migrationBuilder.CreateIndex(
                name: "IX_VidachaKnig_ChitatelId",
                table: "VidachaKnig",
                column: "ChitatelId");

            migrationBuilder.CreateIndex(
                name: "IX_VidachaKnig_idKniga",
                table: "VidachaKnig",
                column: "idKniga");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AbonimentnieKartochki");

            migrationBuilder.DropTable(
                name: "Admin");

            migrationBuilder.DropTable(
                name: "Ekzemplyari");

            migrationBuilder.DropTable(
                name: "KnigiVNalichii");

            migrationBuilder.DropTable(
                name: "VidachaKnig");

            migrationBuilder.DropTable(
                name: "Chitateli");

            migrationBuilder.DropTable(
                name: "KatalogKnig");
        }
    }
}
