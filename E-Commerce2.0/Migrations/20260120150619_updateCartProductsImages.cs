using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_Commerce2._0.Migrations
{
    /// <inheritdoc />
    public partial class updateCartProductsImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProductImage",
                table: "Carts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductImage",
                table: "Carts");
        }
    }
}
