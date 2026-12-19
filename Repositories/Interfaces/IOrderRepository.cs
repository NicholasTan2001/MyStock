using ERPStockMovement.Models;

namespace ERPStockMovement.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order> AddOrder(Order order);
        
        Task<List<Order>> GetAllOrders();

        Task<Order?> GetOrderById(int id);

        Task<bool> DeleteOrder(Order order);
    }
}