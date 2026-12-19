using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERPStockMovement.Migrations.Order
{
    /// <inheritdoc />
    public partial class AddInventoryIdToOrderItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InventoryId",
                table: "OrderItems",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InventoryId",
                table: "OrderItems");
        }
    }
}
