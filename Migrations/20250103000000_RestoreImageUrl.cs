using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Create_database_for_Pokemon.Migrations
{
    /// <inheritdoc />
    public partial class RestoreImageUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop OfficialArtUrl column
            migrationBuilder.DropColumn(
                name: "OfficialArtUrl",
                table: "Pokemon");

            // Rename SpriteUrl back to ImageUrl
            migrationBuilder.RenameColumn(
                name: "SpriteUrl",
                table: "Pokemon",
                newName: "ImageUrl");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Rename ImageUrl back to SpriteUrl
            migrationBuilder.RenameColumn(
                name: "ImageUrl",
                table: "Pokemon",
                newName: "SpriteUrl");

            // Add back OfficialArtUrl column
            migrationBuilder.AddColumn<string>(
                name: "OfficialArtUrl",
                table: "Pokemon",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}