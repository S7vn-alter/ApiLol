using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiLoL.Migrations
{
    /// <inheritdoc />
    public partial class CriacaoTabelaContato5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageChamp",
                table: "Champs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageChamp",
                table: "Champs");
        }
    }
}
