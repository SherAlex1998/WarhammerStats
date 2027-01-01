using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WarhammerStats.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddSystemRules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "has_points",
                table: "game_systems",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "has_teams",
                table: "game_systems",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "game_systems",
                keyColumn: "id",
                keyValue: "AoS",
                columns: new[] { "has_points", "has_teams" },
                values: new object[] { true, false });

            migrationBuilder.UpdateData(
                table: "game_systems",
                keyColumn: "id",
                keyValue: "HorusHeresy",
                columns: new[] { "has_points", "has_teams" },
                values: new object[] { true, false });

            migrationBuilder.UpdateData(
                table: "game_systems",
                keyColumn: "id",
                keyValue: "KillTeam",
                columns: new[] { "has_points", "has_teams" },
                values: new object[] { false, true });

            migrationBuilder.UpdateData(
                table: "game_systems",
                keyColumn: "id",
                keyValue: "Other",
                columns: new[] { "has_points", "has_teams" },
                values: new object[] { true, false });

            migrationBuilder.UpdateData(
                table: "game_systems",
                keyColumn: "id",
                keyValue: "StarCraft",
                columns: new[] { "has_points", "has_teams" },
                values: new object[] { true, false });

            migrationBuilder.UpdateData(
                table: "game_systems",
                keyColumn: "id",
                keyValue: "WH40K",
                columns: new[] { "has_points", "has_teams" },
                values: new object[] { true, true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "has_points",
                table: "game_systems");

            migrationBuilder.DropColumn(
                name: "has_teams",
                table: "game_systems");
        }
    }
}
