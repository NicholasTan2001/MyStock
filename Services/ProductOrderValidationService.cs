using ERPStockMovement.Repositories.Interfaces;
using ERPStockMovement.Services.Interfaces;

namespace ERPStockMovement.Services
{
    public class ProductOrderValidationService : IProductOrderValidationService
    {
        private readonly IOrderRepository _orderRepository;

        public ProductOrderValidationService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<bool> IsProductUsed(int productId)
        {
            var orders = await _orderRepository.GetAllOrders();

            return orders.Any(order =>
                order.OrderItems.Any(item => item.ProductId == productId));
        }
    }
}