using System.ComponentModel.DataAnnotations;

namespace ERPStockMovement.Models
{
    public class OrderAddDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Details { get; set; } = string.Empty;

        [Required]
        [MinLength(1)]
        public List<OrderAddItemDto> OrderItems { get; set; } = new();
    }

    public class OrderAddItemDto
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        public int InventoryId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }


    }
}