using ERPStockMovement.Services;
using Microsoft.AspNetCore.Mvc;

namespace ERPStockMovement.Controllers
{
    [Route("api/dashboard")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        // GET: api/dashboard
        [HttpGet]
        public async Task<IActionResult> GetDashboardSummary()
        {
            var result = await _dashboardService.GetDashboardSummary();

            return Ok(new
            {
                message = "Dashboard data retrieved successfully!",
                data = result
            });
        }
    }
}