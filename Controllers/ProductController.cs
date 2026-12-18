using Microsoft.AspNetCore.Mvc;
using ERPStockMovement.Models;
using ERPStockMovement.Services.Interfaces;

namespace ERPStockMovement.Controllers
{
    [ApiController]
    [Route("api/Products")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: api/products
        [HttpGet]
        public async Task<IActionResult> GetProducts(
            [FromQuery] string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                var allProducts =
                    await _productService.GetAllProducts();

                return Ok(allProducts);
            }

            var products =
                await _productService.SearchProducts(name.Trim());

            return Ok(products);
        }

        // POST: api/products
        [HttpPost]
        public async Task<IActionResult> AddProduct([FromBody] Product product)
        {
            try
            {
                var newProduct = await _productService.AddProduct(product);

                return Ok(new
                {
                    message = "Product successfully added!",
                    data = newProduct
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

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] Product product)
        {
            try
            {
                var updatedProduct = await _productService.UpdateProduct(id, product);

                if (updatedProduct == null)
                {
                    return NotFound(new
                    {
                        message = "Product not found."
                    });
                }

                return Ok(new
                {
                    message = "Product successfully updated!",
                    data = updatedProduct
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

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var deleted = await _productService.DeleteProduct(id);

            if (!deleted)
            {
                return NotFound(new { message = "Product not found." });
            }

            return Ok(new { message = "Product successfully deleted!" });
        }
    }
}
