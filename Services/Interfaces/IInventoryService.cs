using ERPStockMovement.Models;

namespace ERPStockMovement.Services.Interfaces
{
    public interface IInventoryService
    {
        Task<Inventory> CreateInventory(int productId);

        Task<List<InventoryProductDto>> GetAllInventory();

        Task<List<InventoryProductDto>> SearchInventory(string name);

        Task<Inventory> UpdateQuantity(int id, InventoryQuantityUpdateDto request);
    }
}