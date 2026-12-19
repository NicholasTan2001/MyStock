namespace ERPStockMovement.Models
{
    public class InventoryProductDto
    {
        public int InventoryId { get; set; }
        
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string ProductModel { get; set; } = string.Empty;

        public string ProductType { get; set; } = string.Empty;

        public decimal ProductPrice { get; set; }

        public int Quantity { get; set; }
    }
}