using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Migrations.Migrations
{
    /// <inheritdoc />
    public partial class ChangeGamePlatformPropsName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "platform_user_id",
                table: "game_platform_accounts",
                newName: "platform_account_id");

            migrationBuilder.RenameIndex(
                name: "IX_game_platform_accounts_game_platform_id_platform_user_id",
                table: "game_platform_accounts",
                newName: "IX_game_platform_accounts_game_platform_id_platform_account_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "platform_account_id",
                table: "game_platform_accounts",
                newName: "platform_user_id");

            migrationBuilder.RenameIndex(
                name: "IX_game_platform_accounts_game_platform_id_platform_account_id",
                table: "game_platform_accounts",
                newName: "IX_game_platform_accounts_game_platform_id_platform_user_id");
        }
    }
}
