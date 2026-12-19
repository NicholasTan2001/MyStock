using ERPStockMovement.Models;

namespace ERPStockMovement.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllProducts();

        Task<List<Product>> SearchProducts(string name);

        Task<Product> AddProduct(Product product);

        Task<bool> DeleteProduct(Product product);
        
        Task<Product?> UpdateProduct(int id, ProductUpdateDto product);

        Task<Product?> UpdateInventoryId(int productId, int inventoryId);
    }
}