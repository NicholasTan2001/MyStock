using ERPStockMovement.Data;
using ERPStockMovement.Models;
using ERPStockMovement.Repositories.Interfaces;

namespace ERPStockMovement.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly OrderDbContext _context;

        public OrderRepository(OrderDbContext context)
        {
            _context = context;
        }

        public async Task<Order> AddOrder(Order order)
        {
            _context.Orders.Add(order);

            await _context.SaveChangesAsync();

            return order;
        }
    }
}