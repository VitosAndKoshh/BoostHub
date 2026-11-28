using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddIndexToOfferAndOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_orders_offer_id",
                table: "orders");

            migrationBuilder.DropIndex(
                name: "IX_offers_boost_request_id",
                table: "offers");

            migrationBuilder.CreateIndex(
                name: "IX_orders_offer_id",
                table: "orders",
                column: "offer_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_offers_boost_request_id_status",
                table: "offers",
                columns: new[] { "boost_request_id", "status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_orders_offer_id",
                table: "orders");

            migrationBuilder.DropIndex(
                name: "IX_offers_boost_request_id_status",
                table: "offers");

            migrationBuilder.CreateIndex(
                name: "IX_orders_offer_id",
                table: "orders",
                column: "offer_id");

            migrationBuilder.CreateIndex(
                name: "IX_offers_boost_request_id",
                table: "offers",
                column: "boost_request_id");
        }
    }
}
