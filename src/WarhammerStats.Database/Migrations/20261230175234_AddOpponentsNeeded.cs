using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WarhammerStats.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddOpponentsNeeded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "opponents_needed",
                table: "registrations",
                type: "integer",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE registrations AS registration
                SET opponents_needed = opponents.count
                FROM (
                    SELECT registration_id, count(*) AS count
                    FROM registration_players
                    WHERE side = 2
                    GROUP BY registration_id) AS opponents
                WHERE opponents.registration_id = registration.id;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "opponents_needed",
                table: "registrations");
        }
    }
}
