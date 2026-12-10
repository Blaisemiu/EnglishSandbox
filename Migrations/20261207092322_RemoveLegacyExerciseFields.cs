using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EnglishSandbox.Migrations
{
    /// <inheritdoc />
    public partial class RemoveLegacyExerciseFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM [Exercises] WHERE [Type] = 2;");
            migrationBuilder.DropColumn(
                name: "CorrectScenarioOptionId",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "MatchingPairsJson",
                table: "Exercises");

            migrationBuilder.DropColumn(
                name: "ScenarioOptionsJson",
                table: "Exercises");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CorrectScenarioOptionId",
                table: "Exercises",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MatchingPairsJson",
                table: "Exercises",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ScenarioOptionsJson",
                table: "Exercises",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
