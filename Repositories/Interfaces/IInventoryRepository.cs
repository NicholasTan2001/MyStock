using ERPStockMovement.Models;

namespace ERPStockMovement.Repositories.Interfaces
{
    public interface IInventoryRepository
    {
        Task<List<Inventory>> GetAllInventory();

        Task<Inventory> AddInventory(Inventory inventory);

        Task<Inventory?> UpdateInventory(Inventory inventory);

        Task<bool> DeleteInventory(int id);
    }
}