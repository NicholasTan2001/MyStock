using ERPStockMovement.Models;
using ERPStockMovement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace ERPStockMovement.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        private readonly ILogger<OrdersController> _logger;

        public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
        {
            _orderService = orderService;
            _logger = logger;

        }

        // POST: api/orders
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] OrderAddDto request)
        {
            try
            {
                var newOrder = await _orderService.CreateOrder(request);

                return Ok(new
                {
                    message = "Order successfully created!",
                    data = newOrder
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create a new order.");

                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while creating the order."
                });
            }
        }

        // GET: api/orders
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            try
            {
                var orders = await _orderService.GetAllOrders();

                return Ok(new
                {
                    message = "Orders successfully retrieved!",
                    data = orders
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve orders.");

                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while retrieving orders."
                });
            }
        }

        // GET: api/orders/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            try
            {
                var order = await _orderService.GetOrderById(id);

                if (order == null)
                {
                    return NotFound(new
                    {
                        message = "Order not found."
                    });
                }

                return Ok(new
                {
                    message = "Order successfully retrieved!",
                    data = order
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve order with ID {OrderId}.", id);

                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while retrieving the order."
                });
            }
        }

        // DELETE: api/orders/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            try
            {
                await _orderService.DeleteOrder(id);

                return Ok(new
                {
                    message = "Order and its items successfully removed. Inventory quantities restored."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete order with ID {OrderId}.", id);

                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while deleting the order."
                });
            }
        }
    }
}