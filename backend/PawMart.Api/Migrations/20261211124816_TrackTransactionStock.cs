using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PawMart.Api.Migrations
{
    /// <inheritdoc />
    public partial class TrackTransactionStock : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "StockDeducted",
                table: "TransaksiPenjualan",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "TransaksiPenjualan",
                keyColumn: "Id",
                keyValue: 1,
                column: "StockDeducted",
                value: false);

            migrationBuilder.UpdateData(
                table: "TransaksiPenjualan",
                keyColumn: "Id",
                keyValue: 2,
                column: "StockDeducted",
                value: false);

            migrationBuilder.UpdateData(
                table: "TransaksiPenjualan",
                keyColumn: "Id",
                keyValue: 3,
                column: "StockDeducted",
                value: false);

            migrationBuilder.UpdateData(
                table: "TransaksiPenjualan",
                keyColumn: "Id",
                keyValue: 4,
                column: "StockDeducted",
                value: false);

            migrationBuilder.UpdateData(
                table: "TransaksiPenjualan",
                keyColumn: "Id",
                keyValue: 5,
                column: "StockDeducted",
                value: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StockDeducted",
                table: "TransaksiPenjualan");
        }
    }
}
