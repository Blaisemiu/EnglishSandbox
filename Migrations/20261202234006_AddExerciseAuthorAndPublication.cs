using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EnglishSandbox.Migrations
{
    /// <inheritdoc />
    public partial class AddExerciseAuthorAndPublication : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AuthorId",
                table: "Exercises",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPublished",
                table: "Exercises",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Exercises_AuthorId",
                table: "Exercises",
                column: "AuthorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Exercises_Users_AuthorId",
                table: "Exercises",
                column: "AuthorId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Exercises_Users_AuthorId",
                table: "Exercises");

            migrationBuilder.DropIndex(
                name: "IX_Exercises_AuthorId",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "AuthorId",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "IsPublished",
                table: "Exercises");
        }
    }
}
