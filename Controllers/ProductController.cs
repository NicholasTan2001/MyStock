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
        private readonly IInventoryService _inventoryService;

        public ProductController(
            IProductService productService,
            IInventoryService inventoryService)
        {
            _productService = productService;
            _inventoryService = inventoryService;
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

                var newInventory = await _inventoryService.CreateInventory(newProduct.Id);

                var updatedProduct = await _productService.UpdateInventoryId(
                    newProduct.Id,
                    newInventory.Id
                );

                return Ok(new
                {
                    message = "Product and inventory successfully created!",
                    data = updatedProduct
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/products/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(
            int id,
            ProductUpdateDto product)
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

        // DELETE: api/products/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var products = await _productService.GetAllProducts();
                var product = products.FirstOrDefault(p => p.Id == id);

                if (product == null)
                {
                    return NotFound(new { message = "Product not found." });
                }

                int? inventoryId = product.InventoryId;

                if (inventoryId.HasValue)
                {
                    var inventoryDeleted = await _inventoryService.DeleteInventory(inventoryId.Value);

                    if (!inventoryDeleted)
                    {
                        return BadRequest(new { message = "Inventory not found. Product was not deleted." });
                    }
                }

                var deleted = await _productService.DeleteProduct(id);

                if (!deleted)
                {
                    return NotFound(new { message = "Product not found." });
                }

                return Ok(new
                {
                    message = "Product and inventory successfully deleted!"
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
