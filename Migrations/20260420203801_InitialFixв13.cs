using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kursa4API.Migrations
{
    /// <inheritdoc />
    public partial class InitialFixв13 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IdKniga",
                table: "KnigiVNalichii");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdKniga",
                table: "KnigiVNalichii",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
