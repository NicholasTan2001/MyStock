using ERPStockMovement.Data;
using ERPStockMovement.Models;
using ERPStockMovement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ERPStockMovement.Repositories
{
    public class InventoryRepository : IInventoryRepository
    {
        private readonly InventoryDbContext _context;

        public InventoryRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<List<Inventory>> GetAllInventory()
        {
            return await _context.Inventories.ToListAsync();
        }

        public async Task<Inventory> AddInventory(Inventory inventory)
        {
            _context.Inventories.Add(inventory);

            await _context.SaveChangesAsync();

            return inventory;
        }

        public async Task<Inventory?> GetInventoryById(int id)
        {
            return await _context.Inventories.FindAsync(id);
        }

        public async Task<Inventory?> UpdateInventory(Inventory inventory)
        {
            var existingInventory = await _context.Inventories.FindAsync(inventory.Id);

            if (existingInventory == null)
            {
                return null;
            }

            existingInventory.Quantity = inventory.Quantity;

            existingInventory.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return existingInventory;
        }

        public async Task<bool> DeleteInventory(int id)
        {
            var inventory = await _context.Inventories.FindAsync(id);

            if (inventory == null)
            {
                return false;
            }

            _context.Inventories.Remove(inventory);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}