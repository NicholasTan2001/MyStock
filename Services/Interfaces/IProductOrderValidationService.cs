namespace ERPStockMovement.Services.Interfaces
{
    public interface IProductOrderValidationService
    {
        Task<bool> IsProductUsed(int productId);
    }
}