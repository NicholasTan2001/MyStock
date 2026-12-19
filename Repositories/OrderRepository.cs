using ERPStockMovement.Data;
using ERPStockMovement.Models;
using ERPStockMovement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Linq;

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
            try
            {
                _context.Orders.Add(order);

                await _context.SaveChangesAsync();

                return order;
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlException &&
                      (sqlException.Number == 2601 ||
                       sqlException.Number == 2627))
            {
                throw new ArgumentException(
                    "This order already exists. Order Name and Details must be unique."
                );
            }
        }

        public async Task<List<Order>> GetAllOrders()
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .OrderBy(o => o.Id)
                .ToListAsync();
        }

        public async Task<Order?> GetOrderById(int id)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<bool> DeleteOrder(Order order)
        {
            _context.Orders.Remove(order);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}