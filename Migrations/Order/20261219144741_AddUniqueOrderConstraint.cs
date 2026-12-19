using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERPStockMovement.Migrations.Order
{
    /// <inheritdoc />
    public partial class AddUniqueOrderConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Orders_Name_Details",
                table: "Orders",
                columns: new[] { "Name", "Details" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Orders_Name_Details",
                table: "Orders");
        }
    }
}
