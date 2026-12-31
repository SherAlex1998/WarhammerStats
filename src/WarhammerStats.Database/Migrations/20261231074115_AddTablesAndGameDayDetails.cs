using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WarhammerStats.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddTablesAndGameDayDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "description",
                table: "game_days",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_booking_open",
                table: "game_days",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "title",
                table: "game_days",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "club_tables",
                columns: table => new
                {
                    number = table.Column<int>(type: "integer", nullable: false),
                    image_file = table.Column<string>(type: "text", nullable: true),
                    is_hidden = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_club_tables", x => x.number);
                });

            migrationBuilder.InsertData(
                table: "club_tables",
                columns: new[] { "number", "image_file" },
                values: new object[,]
                {
                    { 1, "1.webp" },
                    { 2, "2.webp" },
                    { 3, "3.webp" },
                    { 4, "4.webp" },
                    { 5, "5.webp" },
                    { 6, "6.webp" },
                    { 7, "7.webp" },
                    { 8, "8.webp" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "club_tables");

            migrationBuilder.DropColumn(
                name: "description",
                table: "game_days");

            migrationBuilder.DropColumn(
                name: "is_booking_open",
                table: "game_days");

            migrationBuilder.DropColumn(
                name: "title",
                table: "game_days");
        }
    }
}
