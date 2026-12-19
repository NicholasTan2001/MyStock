using ERPStockMovement.Models;
using ERPStockMovement.Repositories.Interfaces;
using ERPStockMovement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ERPStockMovement.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _inventoryRepository;
        private readonly IProductService _productService;

        public InventoryService(IInventoryRepository inventoryRepository, IProductService productService)
        {
            _inventoryRepository = inventoryRepository;
            _productService = productService;
        }

        public async Task<Inventory> CreateInventory(int productId)
        {
            var inventory = new Inventory
            {
                ProductId = productId,
                Quantity = 0
            };

            return await _inventoryRepository.AddInventory(inventory);
        }

        public async Task<List<InventoryProductDto>> GetAllInventory()
        {
            var inventories = await _inventoryRepository.GetAllInventory();

            var products = await _productService.GetAllProducts();

            var result = inventories.Select(inventory =>
            {
                var product = products.FirstOrDefault(
                    p => p.Id == inventory.ProductId
                );

                return new InventoryProductDto
                {
                    InventoryId = inventory.Id,
                    ProductId = inventory.ProductId,
                    ProductName = product?.Name ?? "Unknown Product",
                    ProductModel = product?.Model ?? "Unknown",
                    ProductType = product?.Type ?? "Unknown",
                    ProductPrice = product?.Price ?? 0m,
                    Quantity = inventory.Quantity
                };
            }).ToList();

            return result;
        }

        public async Task<List<InventoryProductDto>> SearchInventory(string name)
        {
            var inventories = await _inventoryRepository.GetAllInventory();

            var products = await _productService.SearchProducts(name);

            var result = inventories
                .Where(i => products.Any(p => p.Id == i.ProductId))
                .Select(inventory =>
                {
                    var product = products.First(
                        p => p.Id == inventory.ProductId
                    );

                    return new InventoryProductDto
                    {
                        InventoryId = inventory.Id,
                        ProductId = inventory.ProductId,
                        ProductName = product.Name,
                        ProductModel = product.Model,
                        ProductType = product.Type,
                        ProductPrice = product.Price,
                        Quantity = inventory.Quantity
                    };
                }).ToList();

            return result;
        }

        public async Task<Inventory> UpdateQuantity(int id, InventoryQuantityUpdateDto request)
        {
            var inventories = await _inventoryRepository.GetAllInventory();

            var inventory = inventories.FirstOrDefault(i => i.Id == id);

            if (inventory == null)
            {
                throw new KeyNotFoundException("Inventory not found.");
            }

            if (!request.CurrentQuantity.HasValue ||
                !request.ModifyQuantity.HasValue)
            {
                throw new ArgumentException("Please enter both quantities.");
            }

            int newQuantity = request.CurrentQuantity.Value
                              + request.ModifyQuantity.Value;

            if (newQuantity < 0)
            {
                throw new ArgumentException(
                    "Update failed! Inventory quantity cannot be less than 0."
                );
            }

            inventory.Quantity = newQuantity;

            try
            {
                var updatedInventory =
                    await _inventoryRepository.UpdateInventory(inventory);

                if (updatedInventory == null)
                {
                    throw new KeyNotFoundException("Inventory not found.");
                }

                return updatedInventory;
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new ArgumentException(
                    "Inventory was updated by another user. Please refresh and try again."
                );
            }
        }
        public async Task<bool> DeleteInventory(int id)
        {
            return await _inventoryRepository.DeleteInventory(id);
        }
    }


}