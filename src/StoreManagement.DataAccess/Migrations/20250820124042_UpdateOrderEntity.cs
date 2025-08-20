using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StoreManagement.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateOrderEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DeliveryDate",
                table: "Orders",
                newName: "ReadyDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ReadyDate",
                table: "Orders",
                newName: "DeliveryDate");
        }
    }
}
