using Microsoft.AspNetCore.Mvc;

namespace ERPStockMovement.Controllers
{
    [ApiController]
    [Route("api/Products")]
    public class ProductsController : ControllerBase
    {
        private static List<object> products = new()
        {
            new
            {
                productId = 1,
                productName = "Laptop",
                price = 2500.00
            },
            new
            {
                productId = 2,
                productName = "Keyboard",
                price = 100.00
            }
        };

        [HttpGet]
        public IActionResult GetProducts()
        {
            return Ok(products);
        }
    }
}