using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EnglishSandbox.Migrations
{
    /// <inheritdoc />
    public partial class AddMatchingPairs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Pair",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExerciseId = table.Column<int>(type: "int", nullable: false),
                    Term = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Definition = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pair", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pair_Exercises_ExerciseId",
                        column: x => x.ExerciseId,
                        principalTable: "Exercises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pair_ExerciseId",
                table: "Pair",
                column: "ExerciseId");
            migrationBuilder.Sql("""
    INSERT INTO [Pair] ([ExerciseId], [Term], [Definition])
    SELECT exercise.[Id], entry.[key], entry.[value]
    FROM [Exercises] AS exercise
    CROSS APPLY OPENJSON(exercise.[MatchingPairsJson]) AS entry
    WHERE exercise.[Type] = 1 AND entry.[type] = 1;
    """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pair");
        }
    }
}
