using ERPStockMovement.Models;

namespace ERPStockMovement.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<Product>> GetAllProducts();

        Task<List<Product>> SearchProducts(string name);

        Task<Product> AddProduct(Product product);

        Task<Product?> UpdateProduct(int id, ProductUpdateDto product);

        Task<bool> DeleteProduct(int id);

        Task<Product?> UpdateInventoryId(int productId, int inventoryId);

        Task ValidateProductCanBeDeleted(int id);

    }
}