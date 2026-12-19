using ERPStockMovement.Models;
using ERPStockMovement.Services.Interfaces;

namespace ERPStockMovement.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        private readonly IInventoryService _inventoryService;

        public DashboardService(
            IProductService productService,
            IOrderService orderService,
            IInventoryService inventoryService)
        {
            _productService = productService;
            _orderService = orderService;
            _inventoryService = inventoryService;
        }

        public async Task<DashboardDto> GetDashboardSummary()
        {
            var products = await _productService.GetAllProducts();
            var orders = await _orderService.GetAllOrders();
            var inventories = await _inventoryService.GetAllInventory();

            return new DashboardDto
            {
                TotalProducts = products.Count,
                TotalOrders = orders.Count,
                TotalStock = inventories.Sum(i => i.Quantity)
            };
        }
    }
}