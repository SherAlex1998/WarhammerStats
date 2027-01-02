using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace WarhammerStats.Database.Migrations
{
    /// <inheritdoc />
    public partial class ConnectGamesToAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW current_registrations;");

            // The processor reads these messages again and books their games in the new tables.
            migrationBuilder.Sql("""
                UPDATE messages
                SET status = 'Received', attempts = 0, problems = ARRAY[]::text[], error = NULL,
                    processing_started_at = NULL, processed_at = NULL
                WHERE status IN ('Processed', 'NeedsReview', 'Confirmed');
                """);

            migrationBuilder.DropTable(
                name: "registration_players");

            migrationBuilder.DropTable(
                name: "registrations");

            migrationBuilder.DropIndex(
                name: "IX_accounts_name_key",
                table: "accounts");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "accounts",
                newName: "registered_at");

            migrationBuilder.AlterColumn<string>(
                name: "external_id",
                table: "sign_ins",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<DateTime>(
                name: "registered_at",
                table: "accounts",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "now()");

            migrationBuilder.CreateTable(
                name: "games",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    message_id = table.Column<long>(type: "bigint", nullable: true),
                    created_by_account_id = table.Column<long>(type: "bigint", nullable: true),
                    status = table.Column<string>(type: "text", nullable: false),
                    booked_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    game_date = table.Column<DateOnly>(type: "date", nullable: false),
                    table_number = table.Column<int>(type: "integer", nullable: true),
                    system_id = table.Column<string>(type: "text", nullable: true),
                    points = table.Column<int>(type: "integer", nullable: true),
                    opponents_needed = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_games", x => x.id);
                    table.CheckConstraint("CK_games_active_has_table", "status <> 'Active' OR table_number IS NOT NULL");
                    table.ForeignKey(
                        name: "FK_games_accounts_created_by_account_id",
                        column: x => x.created_by_account_id,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_games_game_days_game_date",
                        column: x => x.game_date,
                        principalTable: "game_days",
                        principalColumn: "date",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_games_game_systems_system_id",
                        column: x => x.system_id,
                        principalTable: "game_systems",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_games_messages_message_id",
                        column: x => x.message_id,
                        principalTable: "messages",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "game_players",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    game_id = table.Column<long>(type: "bigint", nullable: false),
                    account_id = table.Column<long>(type: "bigint", nullable: true),
                    name = table.Column<string>(type: "text", nullable: false),
                    side = table.Column<int>(type: "integer", nullable: true),
                    faction_id = table.Column<string>(type: "text", nullable: true),
                    faction_quote = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_game_players", x => x.id);
                    table.ForeignKey(
                        name: "FK_game_players_accounts_account_id",
                        column: x => x.account_id,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_game_players_factions_faction_id",
                        column: x => x.faction_id,
                        principalTable: "factions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_game_players_games_game_id",
                        column: x => x.game_id,
                        principalTable: "games",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_sign_ins_method_nick",
                table: "sign_ins",
                columns: new[] { "method", "nick" },
                unique: true,
                filter: "external_id IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_accounts_name_key",
                table: "accounts",
                column: "name_key",
                unique: true,
                filter: "registered_at IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_game_players_account_id",
                table: "game_players",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "IX_game_players_faction_id",
                table: "game_players",
                column: "faction_id");

            migrationBuilder.CreateIndex(
                name: "IX_game_players_game_id",
                table: "game_players",
                column: "game_id");

            migrationBuilder.CreateIndex(
                name: "IX_games_created_by_account_id",
                table: "games",
                column: "created_by_account_id");

            migrationBuilder.CreateIndex(
                name: "IX_games_game_date_table_number",
                table: "games",
                columns: new[] { "game_date", "table_number" },
                unique: true,
                filter: "status = 'Active'");

            migrationBuilder.CreateIndex(
                name: "IX_games_message_id",
                table: "games",
                column: "message_id");

            migrationBuilder.CreateIndex(
                name: "IX_games_system_id",
                table: "games",
                column: "system_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "game_players");

            migrationBuilder.DropTable(
                name: "games");

            migrationBuilder.DropIndex(
                name: "IX_sign_ins_method_nick",
                table: "sign_ins");

            migrationBuilder.DropIndex(
                name: "IX_accounts_name_key",
                table: "accounts");

            migrationBuilder.DropColumn(
                name: "registered_at",
                table: "accounts");

            migrationBuilder.AlterColumn<string>(
                name: "external_id",
                table: "sign_ins",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "created_at",
                table: "accounts",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now()");

            migrationBuilder.CreateTable(
                name: "registrations",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    game_date = table.Column<DateOnly>(type: "date", nullable: false),
                    message_id = table.Column<long>(type: "bigint", nullable: false),
                    opponents_needed = table.Column<int>(type: "integer", nullable: true),
                    points = table.Column<int>(type: "integer", nullable: true),
                    system_id = table.Column<string>(type: "text", nullable: true),
                    table_number = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_registrations", x => x.id);
                    table.ForeignKey(
                        name: "FK_registrations_game_days_game_date",
                        column: x => x.game_date,
                        principalTable: "game_days",
                        principalColumn: "date",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_registrations_game_systems_system_id",
                        column: x => x.system_id,
                        principalTable: "game_systems",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_registrations_messages_message_id",
                        column: x => x.message_id,
                        principalTable: "messages",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "registration_players",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    faction_id = table.Column<string>(type: "text", nullable: true),
                    faction_quote = table.Column<string>(type: "text", nullable: true),
                    name = table.Column<string>(type: "text", nullable: false),
                    registration_id = table.Column<long>(type: "bigint", nullable: false),
                    side = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_registration_players", x => x.id);
                    table.ForeignKey(
                        name: "FK_registration_players_factions_faction_id",
                        column: x => x.faction_id,
                        principalTable: "factions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_registration_players_registrations_registration_id",
                        column: x => x.registration_id,
                        principalTable: "registrations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_accounts_name_key",
                table: "accounts",
                column: "name_key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_registration_players_faction_id",
                table: "registration_players",
                column: "faction_id");

            migrationBuilder.CreateIndex(
                name: "IX_registration_players_registration_id",
                table: "registration_players",
                column: "registration_id");

            migrationBuilder.CreateIndex(
                name: "IX_registrations_game_date_table_number",
                table: "registrations",
                columns: new[] { "game_date", "table_number" });

            migrationBuilder.CreateIndex(
                name: "IX_registrations_message_id",
                table: "registrations",
                column: "message_id");

            migrationBuilder.CreateIndex(
                name: "IX_registrations_system_id",
                table: "registrations",
                column: "system_id");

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
    }
}
