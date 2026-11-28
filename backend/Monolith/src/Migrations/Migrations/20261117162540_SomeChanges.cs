using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Migrations.Migrations
{
    /// <inheritdoc />
    public partial class SomeChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "rating_unit",
                table: "boost_snapshots");

            migrationBuilder.AddColumn<Guid>(
                name: "unitId",
                table: "games",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "rating_unit_id",
                table: "boost_snapshots",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "rating_end_unit_id",
                table: "boost_requests",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "rating_end_value",
                table: "boost_requests",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "rating_start_unit_id",
                table: "boost_requests",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "rating_start_value",
                table: "boost_requests",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "rating_units",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rating_units", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "game_accounts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    game_platform_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    game_id = table.Column<Guid>(type: "uuid", nullable: false),
                    rating_value = table.Column<int>(type: "integer", nullable: false),
                    rating_unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_game_accounts", x => x.id);
                    table.ForeignKey(
                        name: "FK_game_accounts_game_platform_accounts_game_platform_account_~",
                        column: x => x.game_platform_account_id,
                        principalTable: "game_platform_accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_game_accounts_games_game_id",
                        column: x => x.game_id,
                        principalTable: "games",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_game_accounts_rating_units_rating_unit_id",
                        column: x => x.rating_unit_id,
                        principalTable: "rating_units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_games_unitId",
                table: "games",
                column: "unitId");

            migrationBuilder.CreateIndex(
                name: "IX_boost_snapshots_rating_unit_id",
                table: "boost_snapshots",
                column: "rating_unit_id");

            migrationBuilder.CreateIndex(
                name: "IX_boost_requests_rating_end_unit_id",
                table: "boost_requests",
                column: "rating_end_unit_id");

            migrationBuilder.CreateIndex(
                name: "IX_boost_requests_rating_start_unit_id",
                table: "boost_requests",
                column: "rating_start_unit_id");

            migrationBuilder.CreateIndex(
                name: "IX_game_accounts_game_id_game_platform_account_id",
                table: "game_accounts",
                columns: new[] { "game_id", "game_platform_account_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_game_accounts_game_platform_account_id",
                table: "game_accounts",
                column: "game_platform_account_id");

            migrationBuilder.CreateIndex(
                name: "IX_game_accounts_rating_unit_id",
                table: "game_accounts",
                column: "rating_unit_id");

            migrationBuilder.AddForeignKey(
                name: "FK_boost_requests_rating_units_rating_end_unit_id",
                table: "boost_requests",
                column: "rating_end_unit_id",
                principalTable: "rating_units",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_boost_requests_rating_units_rating_start_unit_id",
                table: "boost_requests",
                column: "rating_start_unit_id",
                principalTable: "rating_units",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_boost_snapshots_rating_units_rating_unit_id",
                table: "boost_snapshots",
                column: "rating_unit_id",
                principalTable: "rating_units",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_games_rating_units_unitId",
                table: "games",
                column: "unitId",
                principalTable: "rating_units",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_boost_requests_rating_units_rating_end_unit_id",
                table: "boost_requests");

            migrationBuilder.DropForeignKey(
                name: "FK_boost_requests_rating_units_rating_start_unit_id",
                table: "boost_requests");

            migrationBuilder.DropForeignKey(
                name: "FK_boost_snapshots_rating_units_rating_unit_id",
                table: "boost_snapshots");

            migrationBuilder.DropForeignKey(
                name: "FK_games_rating_units_unitId",
                table: "games");

            migrationBuilder.DropTable(
                name: "game_accounts");

            migrationBuilder.DropTable(
                name: "rating_units");

            migrationBuilder.DropIndex(
                name: "IX_games_unitId",
                table: "games");

            migrationBuilder.DropIndex(
                name: "IX_boost_snapshots_rating_unit_id",
                table: "boost_snapshots");

            migrationBuilder.DropIndex(
                name: "IX_boost_requests_rating_end_unit_id",
                table: "boost_requests");

            migrationBuilder.DropIndex(
                name: "IX_boost_requests_rating_start_unit_id",
                table: "boost_requests");

            migrationBuilder.DropColumn(
                name: "unitId",
                table: "games");

            migrationBuilder.DropColumn(
                name: "rating_unit_id",
                table: "boost_snapshots");

            migrationBuilder.DropColumn(
                name: "rating_end_unit_id",
                table: "boost_requests");

            migrationBuilder.DropColumn(
                name: "rating_end_value",
                table: "boost_requests");

            migrationBuilder.DropColumn(
                name: "rating_start_unit_id",
                table: "boost_requests");

            migrationBuilder.DropColumn(
                name: "rating_start_value",
                table: "boost_requests");

            migrationBuilder.AddColumn<string>(
                name: "rating_unit",
                table: "boost_snapshots",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
