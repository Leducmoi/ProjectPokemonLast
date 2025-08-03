using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Create_database_for_Pokemon.Migrations
{
    /// <inheritdoc />
    public partial class FixPokemonTypeRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PokemonTypeRelations_PokemonTypes_PokemonTypeId",
                table: "PokemonTypeRelations");

            migrationBuilder.DropIndex(
                name: "IX_PokemonTypeRelations_PokemonTypeId",
                table: "PokemonTypeRelations");

            migrationBuilder.DropColumn(
                name: "PokemonTypeId",
                table: "PokemonTypeRelations");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PokemonTypeId",
                table: "PokemonTypeRelations",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PokemonTypeRelations_PokemonTypeId",
                table: "PokemonTypeRelations",
                column: "PokemonTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_PokemonTypeRelations_PokemonTypes_PokemonTypeId",
                table: "PokemonTypeRelations",
                column: "PokemonTypeId",
                principalTable: "PokemonTypes",
                principalColumn: "Id");
        }
    }
}
