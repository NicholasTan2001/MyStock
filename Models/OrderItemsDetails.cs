namespace ERPStockMovement.Models
{
    public class OrderResponseDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Details { get; set; } = string.Empty;

        public List<OrderItemResponseDto> OrderItems { get; set; } = new();
    }

    public class OrderItemResponseDto
    {
        public int ProductId { get; set; }

        public int InventoryId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string ProductModel { get; set; } = string.Empty;

        public string ProductType { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal Price { get; set; }
    }
}