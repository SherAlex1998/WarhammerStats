using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WarhammerStats.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddGameWeekdays : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "game_weekdays",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_game_weekdays", x => x.id);
                    table.CheckConstraint("CK_game_weekdays_id", "id IN ('Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday')");
                });

            migrationBuilder.CreateTable(
                name: "weekday_aliases",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'9', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    weekday_id = table.Column<string>(type: "text", nullable: false),
                    alias = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_weekday_aliases", x => x.id);
                    table.ForeignKey(
                        name: "FK_weekday_aliases_game_weekdays_weekday_id",
                        column: x => x.weekday_id,
                        principalTable: "game_weekdays",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "game_weekdays",
                columns: new[] { "id", "name", "sort_order" },
                values: new object[,]
                {
                    { "Saturday", "Суббота", 1 },
                    { "Sunday", "Воскресенье", 2 }
                });

            migrationBuilder.InsertData(
                table: "weekday_aliases",
                columns: new[] { "id", "alias", "weekday_id" },
                values: new object[,]
                {
                    { 1, "суббота", "Saturday" },
                    { 2, "сб", "Saturday" },
                    { 3, "saturday", "Saturday" },
                    { 4, "воскресенье", "Sunday" },
                    { 5, "воскресный", "Sunday" },
                    { 6, "воскр", "Sunday" },
                    { 7, "вс", "Sunday" },
                    { 8, "sunday", "Sunday" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_weekday_aliases_weekday_id_alias",
                table: "weekday_aliases",
                columns: new[] { "weekday_id", "alias" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "weekday_aliases");

            migrationBuilder.DropTable(
                name: "game_weekdays");
        }
    }
}
