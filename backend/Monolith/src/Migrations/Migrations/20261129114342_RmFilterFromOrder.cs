using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Migrations.Migrations
{
    /// <inheritdoc />
    public partial class RmFilterFromOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_order_disputes_order_id",
                table: "order_disputes");

            migrationBuilder.CreateIndex(
                name: "IX_order_disputes_order_id",
                table: "order_disputes",
                column: "order_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_order_disputes_order_id",
                table: "order_disputes");

            migrationBuilder.CreateIndex(
                name: "IX_order_disputes_order_id",
                table: "order_disputes",
                column: "order_id",
                unique: true,
                filter: "\"status\" = 'Pending'");
        }
    }
}
