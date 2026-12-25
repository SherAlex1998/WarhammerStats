using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WarhammerStats.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddGameDays : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "game_date",
                table: "registrations",
                type: "date",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "game_days",
                columns: table => new
                {
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    is_cancelled = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    comment = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_game_days", x => x.date);
                });

            migrationBuilder.Sql("""
                UPDATE registrations
                SET game_date = shifted.day + (6 - extract(dow FROM shifted.day)::int)
                FROM (
                    SELECT id, ((coalesce(sent_at, received_at) AT TIME ZONE 'UTC') + interval '5 hours' + interval '5 hours')::date AS day
                    FROM messages) AS shifted
                WHERE shifted.id = registrations.message_id;

                INSERT INTO game_days (date)
                SELECT DISTINCT game_date FROM registrations;
                """);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "game_date",
                table: "registrations",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_registrations_game_date_table_number",
                table: "registrations",
                columns: new[] { "game_date", "table_number" });

            migrationBuilder.AddForeignKey(
                name: "FK_registrations_game_days_game_date",
                table: "registrations",
                column: "game_date",
                principalTable: "game_days",
                principalColumn: "date",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.Sql("""
                CREATE VIEW current_registrations AS
                SELECT
                    registration.id AS registration_id,
                    registration.game_date,
                    registration.table_number,
                    registration.system_id,
                    registration.points,
                    (
                        SELECT string_agg(side.players, ' vs ' ORDER BY side.number)
                        FROM (
                            SELECT player.side AS number, string_agg(player.name, ' + ' ORDER BY player.id) AS players
                            FROM registration_players AS player
                            WHERE player.registration_id = registration.id
                            GROUP BY player.side) AS side
                    ) AS players,
                    registration.message_id
                FROM registrations AS registration
                JOIN messages AS message ON message.id = registration.message_id
                JOIN game_days AS game_day ON game_day.date = registration.game_date
                WHERE message.status IN ('Processed', 'Confirmed')
                    AND NOT game_day.is_cancelled
                    AND NOT EXISTS (
                        SELECT 1
                        FROM registrations AS later_registration
                        JOIN messages AS later_message ON later_message.id = later_registration.message_id
                        WHERE later_registration.game_date = registration.game_date
                            AND later_registration.table_number = registration.table_number
                            AND later_message.status IN ('Processed', 'Confirmed')
                            AND (coalesce(later_message.sent_at, later_message.received_at), later_message.id)
                                > (coalesce(message.sent_at, message.received_at), message.id));
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW current_registrations;");

            migrationBuilder.DropForeignKey(
                name: "FK_registrations_game_days_game_date",
                table: "registrations");

            migrationBuilder.DropTable(
                name: "game_days");

            migrationBuilder.DropIndex(
                name: "IX_registrations_game_date_table_number",
                table: "registrations");

            migrationBuilder.DropColumn(
                name: "game_date",
                table: "registrations");
        }
    }
}
