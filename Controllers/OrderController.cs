using ERPStockMovement.Models;
using ERPStockMovement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ERPStockMovement.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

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
        }
    }
}