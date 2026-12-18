using Microsoft.AspNetCore.Mvc;
using ERPStockMovement.Models;
using ERPStockMovement.Services.Interfaces;

namespace ERPStockMovement.Controllers
{
    [ApiController]
    [Route("api/inventories")]
    public class InventoriesController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoriesController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        // GET: api/inventories
        [HttpGet]
        public async Task<IActionResult> GetAllInventory([FromQuery] string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                var inventories = await _inventoryService.GetAllInventory();

                return Ok(inventories);
            }

            var results = await _inventoryService.SearchInventory(name.Trim());

            return Ok(results);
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
        }

    }


}