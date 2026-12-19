namespace ERPStockMovement.Models
{
    public class ProductUpdateDto
    {
        public string Name { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string Model { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}