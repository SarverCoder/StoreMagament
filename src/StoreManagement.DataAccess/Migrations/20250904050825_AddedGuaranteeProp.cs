using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StoreManagement.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddedGuaranteeProp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Guarantee",
                table: "Stores",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Guarantee",
                table: "Products",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Guarantee",
                table: "Stores");

            migrationBuilder.DropColumn(
                name: "Guarantee",
                table: "Products");
        }
    }
}
