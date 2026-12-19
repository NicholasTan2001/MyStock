using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERPStockMovement.Migrations.Product
{
    /// <inheritdoc />
    public partial class AddUniqueProductConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Products_Name_Type_Model",
                table: "Products",
                columns: new[] { "Name", "Type", "Model" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Products_Name_Type_Model",
                table: "Products");
        }
    }
}
