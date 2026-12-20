using Microsoft.AspNetCore.Mvc;
using ERPStockMovement.Models;
using ERPStockMovement.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace ERPStockMovement.Controllers
{
    [ApiController]
    [Route("api/inventories")]
    public class InventoriesController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;
        private readonly ILogger<InventoriesController> _logger;


        public InventoriesController(IInventoryService inventoryService, ILogger<InventoriesController> logger)
        {
            _inventoryService = inventoryService;
            _logger = logger;
        }

        // GET: api/inventories
        [HttpGet]
        public async Task<IActionResult> GetAllInventory([FromQuery] string? name)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    var inventories = await _inventoryService.GetAllInventory();

                    return Ok(inventories);
                }

                var results = await _inventoryService.SearchInventory(name.Trim());

                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve inventory records.");

                return StatusCode(500, new
                {
                    message = "Failed to retrieve inventory records."
                });
            }
        }

        // PUT: api/inventories/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateQuantity(int id, [FromBody] InventoryQuantityUpdateDto request)
        {
            try
            {
                var updatedInventory = await _inventoryService.UpdateQuantity(id, request);

                return Ok(new
                {
                    message = "Inventory quantity successfully updated!",
                    data = updatedInventory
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
                _logger.LogError(ex, "Failed to update inventory quantity for ID {InventoryId}.", id);

                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while updating inventory quantity."
                });
            }
        }

    }


}