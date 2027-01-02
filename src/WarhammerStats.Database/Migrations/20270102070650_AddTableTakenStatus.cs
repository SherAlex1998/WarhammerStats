using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WarhammerStats.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddTableTakenStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "message_statuses",
                columns: new[] { "id", "description", "name" },
                values: new object[] { "TableTaken", "На этом столе уже записаны другие игроки, бот ответил автору.", "Стол занят" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "message_statuses",
                keyColumn: "id",
                keyValue: "TableTaken");
        }
    }
}
