using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kursa4API.Migrations
{
    /// <inheritdoc />
    public partial class adsdadsa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VidachaKnig_Chitateli",
                table: "VidachaKnig");

            migrationBuilder.DropForeignKey(
                name: "FK_VidachaKnig_KatalogKnig",
                table: "VidachaKnig");

            migrationBuilder.DropIndex(
                name: "IX_VidachaKnig_idKniga",
                table: "VidachaKnig");

            migrationBuilder.AlterColumn<int>(
                name: "ChitatelId",
                table: "VidachaKnig",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "KatalogKnigIdKniga",
                table: "VidachaKnig",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_VidachaKnig_KatalogKnigIdKniga",
                table: "VidachaKnig",
                column: "KatalogKnigIdKniga");

            migrationBuilder.AddForeignKey(
                name: "FK_VidachaKnig_Chitateli_ChitatelId",
                table: "VidachaKnig",
                column: "ChitatelId",
                principalTable: "Chitateli",
                principalColumn: "ChitatelId");

            migrationBuilder.AddForeignKey(
                name: "FK_VidachaKnig_KatalogKnig_KatalogKnigIdKniga",
                table: "VidachaKnig",
                column: "KatalogKnigIdKniga",
                principalTable: "KatalogKnig",
                principalColumn: "IdKniga");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VidachaKnig_Chitateli_ChitatelId",
                table: "VidachaKnig");

            migrationBuilder.DropForeignKey(
                name: "FK_VidachaKnig_KatalogKnig_KatalogKnigIdKniga",
                table: "VidachaKnig");

            migrationBuilder.DropIndex(
                name: "IX_VidachaKnig_KatalogKnigIdKniga",
                table: "VidachaKnig");

            migrationBuilder.DropColumn(
                name: "KatalogKnigIdKniga",
                table: "VidachaKnig");

            migrationBuilder.AlterColumn<int>(
                name: "ChitatelId",
                table: "VidachaKnig",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_VidachaKnig_idKniga",
                table: "VidachaKnig",
                column: "idKniga");

            migrationBuilder.AddForeignKey(
                name: "FK_VidachaKnig_Chitateli",
                table: "VidachaKnig",
                column: "ChitatelId",
                principalTable: "Chitateli",
                principalColumn: "ChitatelId");

            migrationBuilder.AddForeignKey(
                name: "FK_VidachaKnig_KatalogKnig",
                table: "VidachaKnig",
                column: "idKniga",
                principalTable: "KatalogKnig",
                principalColumn: "IdKniga");
        }
    }
}
