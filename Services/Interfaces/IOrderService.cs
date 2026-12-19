using ERPStockMovement.Models;

namespace ERPStockMovement.Services.Interfaces
{
    public interface IOrderService
    {
        Task<Order> CreateOrder(OrderAddDto request);
    }
}