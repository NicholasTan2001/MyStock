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
        private readonly IProductService _productService;

        public OrderService(IOrderRepository orderRepository, IInventoryService inventoryService, IProductService productService)
        {
            _orderRepository = orderRepository;
            _inventoryService = inventoryService;
            _productService = productService;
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

            var products = await _productService.GetAllProducts();

            foreach (var item in request.OrderItems)
            {
                var inventory = inventories.FirstOrDefault(
                    i => i.InventoryId == item.InventoryId &&
                         i.ProductId == item.ProductId
                );

                if (inventory == null)
                {
                    throw new ArgumentException(
                        $"Inventory not found for Inventory ID {item.InventoryId}.");
                }

                int totalRequested = request.OrderItems
                    .Where(i => i.InventoryId == item.InventoryId)
                    .Sum(i => i.Quantity);

                if (totalRequested > inventory.Quantity)
                {
                    throw new ArgumentException(
                        $"Insufficient stock for {inventory.ProductName}. Available: {inventory.Quantity}.");
                }

                var product = products.FirstOrDefault(
                    p => p.Id == item.ProductId
                );

                if (product == null)
                {
                    throw new ArgumentException(
                        $"Product not found for Product ID {item.ProductId}.");
                }
            }

            var order = new Order
            {
                Name = request.Name.Trim(),
                Details = request.Details.Trim(),

                OrderItems = request.OrderItems.Select(item =>
                {
                    var product = products.First(
                        p => p.Id == item.ProductId
                    );

                    return new OrderItem
                    {
                        InventoryId = item.InventoryId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Price = product.Price
                    };

                }).ToList()
            };

            var newOrder = await _orderRepository.AddOrder(order);

            foreach (var item in request.OrderItems
                .GroupBy(i => i.InventoryId)
                .Select(g => new
                {
                    InventoryId = g.Key,
                    Quantity = g.Sum(i => i.Quantity)
                }))
            {
                var inventory = inventories.First(
                    i => i.InventoryId == item.InventoryId
                );

                await _inventoryService.UpdateQuantity(
                    inventory.InventoryId,
                    new InventoryQuantityUpdateDto
                    {
                        CurrentQuantity = inventory.Quantity,
                        ModifyQuantity = -item.Quantity
                    }
                );
            }

            return newOrder;
        }

        public async Task<List<OrderDetailsDto>> GetAllOrders()
        {
            var orders = await _orderRepository.GetAllOrders();

            return orders.Select(order => new OrderDetailsDto
            {
                Id = order.Id,
                Name = order.Name,
                Details = order.Details
            }).ToList();
        }

        public async Task<OrderResponseDto?> GetOrderById(int id)
        {
            var order = await _orderRepository.GetOrderById(id);

            if (order == null)
                return null;

            var products = await _productService.GetAllProducts();

            var result = new OrderResponseDto
            {
                Id = order.Id,
                Name = order.Name,
                Details = order.Details,

                OrderItems = order.OrderItems.Select(item =>
                {
                    var product = products.FirstOrDefault(
                        p => p.Id == item.ProductId);

                    return new OrderItemResponseDto
                    {
                        InventoryId = item.InventoryId,
                        ProductId = item.ProductId,
                        ProductName = product?.Name ?? "Unknown Product",
                        ProductModel = product?.Model ?? "Unknown",
                        ProductType = product?.Type ?? "Unknown",
                        Quantity = item.Quantity,
                        Price = item.Price
                    };
                }).ToList()
            };

            return result;
        }

        public async Task<bool> DeleteOrder(int id)
        {
            var order = await _orderRepository.GetOrderById(id);

            if (order == null)
            {
                throw new KeyNotFoundException("Order not found.");
            }

            var inventories = await _inventoryService.GetAllInventory();

            var orderItems = order.OrderItems
                .GroupBy(item => item.InventoryId)
                .Select(group => new
                {
                    InventoryId = group.Key,
                    ProductId = group.First().ProductId,
                    Quantity = group.Sum(item => item.Quantity)
                })
                .ToList();

            foreach (var item in orderItems)
            {
                var inventory = inventories.FirstOrDefault(
                    i => i.InventoryId == item.InventoryId &&
                         i.ProductId == item.ProductId
                );

                if (inventory == null)
                {
                    throw new KeyNotFoundException(
                        $"Inventory not found for Inventory ID {item.InventoryId}."
                    );
                }
            }

            foreach (var item in orderItems)
            {
                var inventory = inventories.First(
                    i => i.InventoryId == item.InventoryId
                );

                await _inventoryService.UpdateQuantity(
                    inventory.InventoryId,
                    new InventoryQuantityUpdateDto
                    {
                        CurrentQuantity = inventory.Quantity,
                        ModifyQuantity = item.Quantity
                    }
                );
            }

            await _orderRepository.DeleteOrder(order);

            return true;
        }
    }
}