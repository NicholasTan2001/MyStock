using Microsoft.AspNetCore.Mvc;
using ERPStockMovement.Models;
using ERPStockMovement.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace ERPStockMovement.Controllers
{
    [ApiController]
    [Route("api/Products")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IInventoryService _inventoryService;
        private readonly ILogger<ProductController> _logger;

        public ProductController(IProductService productService, IInventoryService inventoryService, ILogger<ProductController> logger)
        {
            _productService = productService;
            _inventoryService = inventoryService;
            _logger = logger;
        }

        // GET: api/products
        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] string? name)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    var allProducts = await _productService.GetAllProducts();

                    return Ok(allProducts);
                }

                var products = await _productService.SearchProducts(name.Trim());

                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve products.");

                return StatusCode(500, new
                {
                    message = "Failed to retrieve products."
                });
            }
        }

        // POST: api/products
        [HttpPost]
        public async Task<IActionResult> AddProduct([FromBody] Product product)
        {
            try
            {
                var newProduct = await _productService.AddProduct(product);

                var newInventory = await _inventoryService.CreateInventory(newProduct.Id);

                var updatedProduct = await _productService.UpdateInventoryId(newProduct.Id, newInventory.Id);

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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create product and inventory.");

                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while creating the product."
                });
            }
        }

        // PUT: api/products/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, ProductUpdateDto product)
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update product with ID {ProductId}.", id);

                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while updating the product."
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

                await _productService.ValidateProductCanBeDeleted(id);

                if (product.InventoryId.HasValue)
                {
                    var inventoryDeleted = await _inventoryService.DeleteInventory(product.InventoryId.Value);

                    if (!inventoryDeleted)
                    {
                        return BadRequest(new
                        {
                            message = "Inventory not found. Product was not deleted."
                        });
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete product with ID {ProductId}.", id);

                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while deleting the product."
                });
            }
        }
    }
}
