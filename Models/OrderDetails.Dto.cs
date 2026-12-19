namespace ERPStockMovement.Models
{
    public class OrderDetailsDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Details { get; set; } = string.Empty;
    }
}