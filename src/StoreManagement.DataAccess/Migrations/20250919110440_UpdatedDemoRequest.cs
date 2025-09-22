using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StoreManagement.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedDemoRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Admins",
                keyColumn: "Id",
                keyValue: -1L,
                column: "CreateAt",
                value: new DateTime(2025, 9, 19, 11, 4, 39, 658, DateTimeKind.Utc).AddTicks(6227));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Admins",
                keyColumn: "Id",
                keyValue: -1L,
                column: "CreateAt",
                value: new DateTime(2025, 9, 18, 9, 30, 16, 966, DateTimeKind.Utc).AddTicks(354));
        }
    }
}
