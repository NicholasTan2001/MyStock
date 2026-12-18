using System.ComponentModel.DataAnnotations;

namespace ERPStockMovement.Models
{
    public class InventoryQuantityUpdateDto
    {
        [Required]
        public int? CurrentQuantity { get; set; }

        [Required]
        public int? ModifyQuantity { get; set; }
    }
}