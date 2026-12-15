using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookStore_Data.Migrations
{
    /// <inheritdoc />
    public partial class AddIsAcceptedColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsAccepted",
                table: "Books",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2026, 12, 15, 9, 25, 50, 461, DateTimeKind.Local).AddTicks(1650));

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2026, 12, 15, 9, 25, 50, 461, DateTimeKind.Local).AddTicks(1708));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                column: "IsAccepted",
                value: true);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                column: "IsAccepted",
                value: true);

            migrationBuilder.UpdateData(
                table: "Purchases",
                keyColumns: new[] { "BookId", "ClientId" },
                keyValues: new object[] { 1, 1 },
                column: "PurchaseDate",
                value: new DateTime(2026, 12, 15, 9, 25, 50, 461, DateTimeKind.Local).AddTicks(8715));

            migrationBuilder.UpdateData(
                table: "Purchases",
                keyColumns: new[] { "BookId", "ClientId" },
                keyValues: new object[] { 2, 2 },
                column: "PurchaseDate",
                value: new DateTime(2026, 12, 15, 9, 25, 50, 461, DateTimeKind.Local).AddTicks(8746));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAccepted",
                table: "Books");

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2026, 11, 30, 10, 54, 30, 998, DateTimeKind.Local).AddTicks(965));

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2026, 11, 30, 10, 54, 30, 998, DateTimeKind.Local).AddTicks(1027));

            migrationBuilder.UpdateData(
                table: "Purchases",
                keyColumns: new[] { "BookId", "ClientId" },
                keyValues: new object[] { 1, 1 },
                column: "PurchaseDate",
                value: new DateTime(2026, 11, 30, 10, 54, 30, 998, DateTimeKind.Local).AddTicks(9261));

            migrationBuilder.UpdateData(
                table: "Purchases",
                keyColumns: new[] { "BookId", "ClientId" },
                keyValues: new object[] { 2, 2 },
                column: "PurchaseDate",
                value: new DateTime(2026, 11, 30, 10, 54, 30, 998, DateTimeKind.Local).AddTicks(9297));
        }
    }
}
