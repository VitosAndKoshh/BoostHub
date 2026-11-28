using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddBoostSessionAndChangeBoostSnapshot : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_boost_snapshots_orders_order_id",
                table: "boost_snapshots");

            migrationBuilder.RenameColumn(
                name: "order_id",
                table: "boost_snapshots",
                newName: "session_id");

            migrationBuilder.RenameIndex(
                name: "IX_boost_snapshots_order_id",
                table: "boost_snapshots",
                newName: "IX_boost_snapshots_session_id");

            migrationBuilder.CreateTable(
                name: "boost_sessions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    order_id = table.Column<Guid>(type: "uuid", nullable: false),
                    rating_start_value = table.Column<int>(type: "integer", nullable: false),
                    rating_start_unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    rating_end_value = table.Column<int>(type: "integer", nullable: false),
                    rating_end_unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    started_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_boost_sessions", x => x.id);
                    table.ForeignKey(
                        name: "FK_boost_sessions_orders_order_id",
                        column: x => x.order_id,
                        principalTable: "orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_boost_sessions_rating_units_rating_end_unit_id",
                        column: x => x.rating_end_unit_id,
                        principalTable: "rating_units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_boost_sessions_rating_units_rating_start_unit_id",
                        column: x => x.rating_start_unit_id,
                        principalTable: "rating_units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_boost_sessions_order_id",
                table: "boost_sessions",
                column: "order_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_boost_sessions_rating_end_unit_id",
                table: "boost_sessions",
                column: "rating_end_unit_id");

            migrationBuilder.CreateIndex(
                name: "IX_boost_sessions_rating_start_unit_id",
                table: "boost_sessions",
                column: "rating_start_unit_id");

            migrationBuilder.AddForeignKey(
                name: "FK_boost_snapshots_boost_sessions_session_id",
                table: "boost_snapshots",
                column: "session_id",
                principalTable: "boost_sessions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_boost_snapshots_boost_sessions_session_id",
                table: "boost_snapshots");

            migrationBuilder.DropTable(
                name: "boost_sessions");

            migrationBuilder.RenameColumn(
                name: "session_id",
                table: "boost_snapshots",
                newName: "order_id");

            migrationBuilder.RenameIndex(
                name: "IX_boost_snapshots_session_id",
                table: "boost_snapshots",
                newName: "IX_boost_snapshots_order_id");

            migrationBuilder.AddForeignKey(
                name: "FK_boost_snapshots_orders_order_id",
                table: "boost_snapshots",
                column: "order_id",
                principalTable: "orders",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
