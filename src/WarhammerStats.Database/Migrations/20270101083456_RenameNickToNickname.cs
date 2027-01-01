using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WarhammerStats.Database.Migrations
{
    /// <inheritdoc />
    public partial class RenameNickToNickname : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "nick",
                table: "sign_ins",
                newName: "nickname");

            migrationBuilder.RenameIndex(
                name: "IX_sign_ins_method_nick",
                table: "sign_ins",
                newName: "IX_sign_ins_method_nickname");

            migrationBuilder.RenameColumn(
                name: "shows_nick",
                table: "accounts",
                newName: "shows_nickname");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "nickname",
                table: "sign_ins",
                newName: "nick");

            migrationBuilder.RenameIndex(
                name: "IX_sign_ins_method_nickname",
                table: "sign_ins",
                newName: "IX_sign_ins_method_nick");

            migrationBuilder.RenameColumn(
                name: "shows_nickname",
                table: "accounts",
                newName: "shows_nick");
        }
    }
}
