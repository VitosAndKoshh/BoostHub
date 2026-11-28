using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderDisputeAndConfirmation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "order_completions");

            migrationBuilder.DropColumn(
                name: "disputed_at",
                table: "orders");

            migrationBuilder.AddColumn<string>(
                name: "nickname",
                table: "customers",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "nickname",
                table: "boosters",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "order_confirmations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    order_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    booster_confirmed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    customer_confirmed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_order_confirmations", x => x.id);
                    table.ForeignKey(
                        name: "FK_order_confirmations_orders_order_id",
                        column: x => x.order_id,
                        principalTable: "orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "order_disputes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    order_id = table.Column<Guid>(type: "uuid", nullable: false),
                    initiated_by_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reason = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    resolved_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    resolved_by_account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    resolution = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_order_disputes", x => x.id);
                    table.ForeignKey(
                        name: "FK_order_disputes_accounts_initiated_by_account_id",
                        column: x => x.initiated_by_account_id,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_order_disputes_accounts_resolved_by_account_id",
                        column: x => x.resolved_by_account_id,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_order_disputes_orders_order_id",
                        column: x => x.order_id,
                        principalTable: "orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_order_confirmations_order_id",
                table: "order_confirmations",
                column: "order_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_order_disputes_initiated_by_account_id",
                table: "order_disputes",
                column: "initiated_by_account_id");

            migrationBuilder.CreateIndex(
                name: "IX_order_disputes_order_id",
                table: "order_disputes",
                column: "order_id",
                unique: true,
                filter: "\"status\" = 'Pending'");

            migrationBuilder.CreateIndex(
                name: "IX_order_disputes_resolved_by_account_id",
                table: "order_disputes",
                column: "resolved_by_account_id");

            migrationBuilder.CreateIndex(
                name: "IX_order_disputes_status",
                table: "order_disputes",
                column: "status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "order_confirmations");

            migrationBuilder.DropTable(
                name: "order_disputes");

            migrationBuilder.DropColumn(
                name: "nickname",
                table: "customers");

            migrationBuilder.DropColumn(
                name: "nickname",
                table: "boosters");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "disputed_at",
                table: "orders",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "order_completions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    booster_confirmed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    customer_confirmed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    dispute_reason = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    disputed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    disputed_by_account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    order_id = table.Column<Guid>(type: "uuid", nullable: false),
                    resolution = table.Column<string>(type: "text", nullable: true),
                    resolved_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    resolved_by_account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_order_completions", x => x.id);
                    table.ForeignKey(
                        name: "FK_order_completions_accounts_disputed_by_account_id",
                        column: x => x.disputed_by_account_id,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_order_completions_accounts_resolved_by_account_id",
                        column: x => x.resolved_by_account_id,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_order_completions_orders_order_id",
                        column: x => x.order_id,
                        principalTable: "orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_order_completions_disputed_by_account_id",
                table: "order_completions",
                column: "disputed_by_account_id");

            migrationBuilder.CreateIndex(
                name: "IX_order_completions_order_id",
                table: "order_completions",
                column: "order_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_order_completions_resolved_by_account_id",
                table: "order_completions",
                column: "resolved_by_account_id");

            migrationBuilder.CreateIndex(
                name: "IX_order_completions_status",
                table: "order_completions",
                column: "status");
        }
    }
}
