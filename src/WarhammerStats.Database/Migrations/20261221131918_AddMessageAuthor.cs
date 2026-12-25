using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WarhammerStats.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddMessageAuthor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "author_name",
                table: "messages",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "author_telegram_id",
                table: "messages",
                type: "bigint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "author_name",
                table: "messages");

            migrationBuilder.DropColumn(
                name: "author_telegram_id",
                table: "messages");
        }
    }
}
