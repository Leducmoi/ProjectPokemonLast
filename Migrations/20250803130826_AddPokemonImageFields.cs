using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Create_database_for_Pokemon.Migrations
{
    /// <inheritdoc />
    public partial class AddPokemonImageFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImageUrl",
                table: "Pokemon",
                newName: "SpriteUrl");

            migrationBuilder.AddColumn<string>(
                name: "OfficialArtUrl",
                table: "Pokemon",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OfficialArtUrl",
                table: "Pokemon");

            migrationBuilder.RenameColumn(
                name: "SpriteUrl",
                table: "Pokemon",
                newName: "ImageUrl");
        }
    }
}
