using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WarhammerStats.Database.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAliases : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "system_aliases",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.AlterColumn<int>(
                name: "id",
                table: "faction_aliases",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:IdentitySequenceOptions", "'210', '1', '', '', 'False', '1'")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                .OldAnnotation("Npgsql:IdentitySequenceOptions", "'208', '1', '', '', 'False', '1'")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.InsertData(
                table: "faction_aliases",
                columns: new[] { "id", "alias", "faction_id" },
                values: new object[,]
                {
                    { 208, "детишки", "emperors_children" },
                    { 209, "дети", "emperors_children" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 208);

            migrationBuilder.DeleteData(
                table: "faction_aliases",
                keyColumn: "id",
                keyValue: 209);

            migrationBuilder.AlterColumn<int>(
                name: "id",
                table: "faction_aliases",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:IdentitySequenceOptions", "'208', '1', '', '', 'False', '1'")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                .OldAnnotation("Npgsql:IdentitySequenceOptions", "'210', '1', '', '', 'False', '1'")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.InsertData(
                table: "faction_aliases",
                columns: new[] { "id", "alias", "faction_id" },
                values: new object[,]
                {
                    { 62, "кастодиан", "adeptus_custodes" },
                    { 123, "tsons", "thousand_sons" },
                    { 127, "тсоны", "thousand_sons" }
                });

            migrationBuilder.InsertData(
                table: "system_aliases",
                columns: new[] { "id", "alias", "system_id" },
                values: new object[] { 6, "war40", "WH40K" });
        }
    }
}
