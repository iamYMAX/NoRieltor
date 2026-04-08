using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RealEstatePlatform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUserBotState : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserBotStates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TelegramId = table.Column<long>(type: "INTEGER", nullable: false),
                    State = table.Column<string>(type: "TEXT", nullable: false),
                    DraftJson = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserBotStates", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserBotStates_TelegramId",
                table: "UserBotStates",
                column: "TelegramId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserBotStates");
        }
    }
}
