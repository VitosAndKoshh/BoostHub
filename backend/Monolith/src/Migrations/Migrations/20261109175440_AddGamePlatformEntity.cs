using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddGamePlatformEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_game_platform_accounts_accounts_account_id",
                table: "game_platform_accounts");

            migrationBuilder.DropIndex(
                name: "IX_game_platform_accounts_platform_platform_user_id",
                table: "game_platform_accounts");

            migrationBuilder.DropColumn(
                name: "platform",
                table: "game_platform_accounts");

            migrationBuilder.AddColumn<Guid>(
                name: "AccountEntityId",
                table: "game_platform_accounts",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "game_platform_id",
                table: "game_platform_accounts",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "game_platforms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    platform = table.Column<string>(type: "text", nullable: false),
                    code = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_game_platforms", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_game_platform_accounts_AccountEntityId",
                table: "game_platform_accounts",
                column: "AccountEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_game_platform_accounts_game_platform_id_platform_user_id",
                table: "game_platform_accounts",
                columns: new[] { "game_platform_id", "platform_user_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_game_platforms_code",
                table: "game_platforms",
                column: "code",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_game_platform_accounts_accounts_AccountEntityId",
                table: "game_platform_accounts",
                column: "AccountEntityId",
                principalTable: "accounts",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_game_platform_accounts_accounts_account_id",
                table: "game_platform_accounts",
                column: "account_id",
                principalTable: "accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_game_platform_accounts_game_platforms_game_platform_id",
                table: "game_platform_accounts",
                column: "game_platform_id",
                principalTable: "game_platforms",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_game_platform_accounts_accounts_AccountEntityId",
                table: "game_platform_accounts");

            migrationBuilder.DropForeignKey(
                name: "FK_game_platform_accounts_accounts_account_id",
                table: "game_platform_accounts");

            migrationBuilder.DropForeignKey(
                name: "FK_game_platform_accounts_game_platforms_game_platform_id",
                table: "game_platform_accounts");

            migrationBuilder.DropTable(
                name: "game_platforms");

            migrationBuilder.DropIndex(
                name: "IX_game_platform_accounts_AccountEntityId",
                table: "game_platform_accounts");

            migrationBuilder.DropIndex(
                name: "IX_game_platform_accounts_game_platform_id_platform_user_id",
                table: "game_platform_accounts");

            migrationBuilder.DropColumn(
                name: "AccountEntityId",
                table: "game_platform_accounts");

            migrationBuilder.DropColumn(
                name: "game_platform_id",
                table: "game_platform_accounts");

            migrationBuilder.AddColumn<string>(
                name: "platform",
                table: "game_platform_accounts",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_game_platform_accounts_platform_platform_user_id",
                table: "game_platform_accounts",
                columns: new[] { "platform", "platform_user_id" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_game_platform_accounts_accounts_account_id",
                table: "game_platform_accounts",
                column: "account_id",
                principalTable: "accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
