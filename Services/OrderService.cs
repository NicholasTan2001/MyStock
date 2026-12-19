using ERPStockMovement.Models;
using ERPStockMovement.Repositories.Interfaces;
using ERPStockMovement.Services.Interfaces;
using System.Linq;

namespace ERPStockMovement.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IInventoryService _inventoryService;

        public OrderService(IOrderRepository orderRepository, IInventoryService inventoryService)
        {
            _orderRepository = orderRepository;
            _inventoryService = inventoryService;
        }

        public async Task<Order> CreateOrder(OrderAddDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                throw new ArgumentException("Order name is required.");

            if (string.IsNullOrWhiteSpace(request.Details))
                throw new ArgumentException("Order details are required.");

            if (request.OrderItems == null || request.OrderItems.Count == 0)
                throw new ArgumentException("Please add at least one product.");

            foreach (var item in request.OrderItems)
            {
                if (item.ProductId <= 0 || item.Quantity <= 0)
                    throw new ArgumentException("Invalid product or quantity.");
            }

            var inventories = await _inventoryService.GetAllInventory();

            foreach (var item in request.OrderItems)
            {
                var inventory = inventories.FirstOrDefault(
                    i => i.ProductId == item.ProductId);

                if (inventory == null)
                    throw new ArgumentException(
                        $"Inventory not found for Product ID {item.ProductId}.");

                int totalRequested = request.OrderItems
                    .Where(i => i.ProductId == item.ProductId)
                    .Sum(i => i.Quantity);

                if (totalRequested > inventory.Quantity)
                    throw new ArgumentException(
                        $"Insufficient stock for {inventory.ProductName}. Available: {inventory.Quantity}.");
            }

            var order = new Order
            {
                Name = request.Name.Trim(),
                Details = request.Details.Trim(),
                OrderItems = request.OrderItems.Select(item => new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity
                }).ToList()
            };

            var newOrder = await _orderRepository.AddOrder(order);

            foreach (var item in request.OrderItems
                .GroupBy(i => i.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    Quantity = g.Sum(i => i.Quantity)
                }))
            {
                var inventory = inventories.First(i => i.ProductId == item.ProductId);

                await _inventoryService.UpdateQuantity(inventory.InventoryId, new InventoryQuantityUpdateDto
                {
                    CurrentQuantity = inventory.Quantity,
                    ModifyQuantity = -item.Quantity
                });
            }

            return newOrder;
        }
    }
}