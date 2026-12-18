using ERPStockMovement.Models;
using ERPStockMovement.Repositories.Interfaces;
using ERPStockMovement.Services.Interfaces;

namespace ERPStockMovement.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<List<Product>> GetAllProducts()
        {
            return await _productRepository.GetAllProducts();
        }

        public async Task<List<Product>> SearchProducts(string name)
        {
            return await _productRepository.SearchProducts(name);
        }

        public async Task<Product> AddProduct(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ArgumentException("Product name is required.");

            if (string.IsNullOrWhiteSpace(product.Type))
                throw new ArgumentException("Product type is required.");

            if (string.IsNullOrWhiteSpace(product.Model))
                throw new ArgumentException("Product model is required.");

            if (product.Price <= 0)
                throw new ArgumentException("Product price must be greater than 0.");

            product.Name = product.Name.Trim();
            product.Type = product.Type.Trim();
            product.Model = product.Model.Trim();

            return await _productRepository.AddProduct(product);
        }

        public async Task<Product?> UpdateProduct(int id, Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ArgumentException("Product name is required.");

            if (string.IsNullOrWhiteSpace(product.Type))
                throw new ArgumentException("Product type is required.");

            if (string.IsNullOrWhiteSpace(product.Model))
                throw new ArgumentException("Product model is required.");

            if (product.Price <= 0)
                throw new ArgumentException("Product price must be greater than 0.");

            product.Name = product.Name.Trim();
            product.Type = product.Type.Trim();
            product.Model = product.Model.Trim();

            return await _productRepository.UpdateProduct(id, product);
        }

        public async Task<bool> DeleteProduct(int id)
        {
            return await _productRepository.DeleteProduct(id);
        }
    }
}