using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StoreManagement.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddedSuperAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Admins",
                columns: new[] { "Id", "AdminRole", "CreateAt", "FullName", "IsActive", "PasswordHash", "PasswordSalt", "PhoneNumber", "PhotoPath", "UpdateAt", "UserName" },
                values: new object[] { -1L, 1, new DateTime(2025, 9, 15, 7, 15, 38, 280, DateTimeKind.Utc).AddTicks(6233), "Adminjon Adminov", true, "oLSi4ZP9LmBgKLgsZFlhzAaIiZNWx2+WDXnePVHdADk=", "9f7d6dc5-34b4-4b66-a65e-0dc2fc17c0db", "+999999999", null, null, "Admin123" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Admins",
                keyColumn: "Id",
                keyValue: -1L);
        }
    }
}
