using ERPStockMovement.Models;

namespace ERPStockMovement.Services
{
    public interface IDashboardService
    {
        Task<DashboardDto> GetDashboardSummary();
    }
}