using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WarhammerStats.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddMessageStatuses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "message_statuses",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_message_statuses", x => x.id);
                });

            migrationBuilder.InsertData(
                table: "message_statuses",
                columns: new[] { "id", "description", "name" },
                values: new object[,]
                {
                    { "Confirmed", "Админ проверил: разобрано верно.", "Подтверждено" },
                    { "Failed", "Обработать не получилось после нескольких попыток.", "Ошибка" },
                    { "NeedsReview", "Есть сомнения в разборе: решает админ.", "Нужна проверка" },
                    { "NotRegistration", "Болтовня или поиск соперника, игр в сообщении нет.", "Не регистрация" },
                    { "Processed", "Регистрация найдена, все проверки прошли.", "Разобрано" },
                    { "Processing", "Обработчик разбирает сообщение прямо сейчас.", "Обрабатывается" },
                    { "Received", "Сообщение сохранено, обработчик его ещё не взял.", "Ждёт обработки" },
                    { "Rejected", "Админ проверил: разобрано неверно или это не регистрация.", "Отклонено" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_messages_message_statuses_status",
                table: "messages",
                column: "status",
                principalTable: "message_statuses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_messages_message_statuses_status",
                table: "messages");

            migrationBuilder.DropTable(
                name: "message_statuses");
        }
    }
}
