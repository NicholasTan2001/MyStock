using ERPStockMovement.Models;

namespace ERPStockMovement.Services.Interfaces
{
    public interface IOrderService
    {
        Task<Order> CreateOrder(OrderAddDto request);

        Task<List<OrderDetailsDto>> GetAllOrders();

        Task<OrderResponseDto?> GetOrderById(int id);

        Task<bool> DeleteOrder(int id);
    }
}