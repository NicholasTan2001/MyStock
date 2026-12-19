using ERPStockMovement.Models;

namespace ERPStockMovement.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order> AddOrder(Order order);
    }
}