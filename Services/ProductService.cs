using ERPStockMovement.Models;
using ERPStockMovement.Repositories.Interfaces;
using ERPStockMovement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ERPStockMovement.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IProductOrderValidationService _productOrderValidationService;

        public ProductService(IProductRepository productRepository, IProductOrderValidationService productOrderValidationService)
        {
            _productRepository = productRepository;
            _productOrderValidationService = productOrderValidationService;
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

            var products = await _productRepository.GetAllProducts();

            var existingProduct = products.FirstOrDefault(p =>
                p.Name.Trim().ToLower() == product.Name.Trim().ToLower() &&
                p.Type.Trim().ToLower() == product.Type.Trim().ToLower() &&
                p.Model.Trim().ToLower() == product.Model.Trim().ToLower()
            );

            if (existingProduct != null)
            {
                throw new ArgumentException("This product already exists.");
            }

            return await _productRepository.AddProduct(product);
        }

        public async Task ValidateProductCanBeDeleted(int id)
        {
            bool isProductUsed = await _productOrderValidationService.IsProductUsed(id);

            if (isProductUsed)
            {
                throw new ArgumentException(
                    "Product cannot be deleted because it is associated with an existing order."
                );
            }
        }

        public async Task<Product?> UpdateInventoryId(int productId, int inventoryId)
        {
            return await _productRepository.UpdateInventoryId(productId, inventoryId);
        }

        public async Task<Product?> UpdateProduct(int id, ProductUpdateDto product)
        {
            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ArgumentException("Product name is required.");

            if (string.IsNullOrWhiteSpace(product.Type))
                throw new ArgumentException("Product type is required.");

            if (string.IsNullOrWhiteSpace(product.Model))
                throw new ArgumentException("Product model is required.");

            if (product.RowVersion == null || product.RowVersion.Length == 0)
            {
                throw new ArgumentException("Product version is missing. Please refresh and try again.");
            }

            if (product.Price <= 0)
                throw new ArgumentException("Product price must be greater than 0.");

            product.Name = product.Name.Trim();
            product.Type = product.Type.Trim();
            product.Model = product.Model.Trim();

            try
            {
                return await _productRepository.UpdateProduct(id, product);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new ArgumentException("Product details were updated by another user. Please refresh and try again.");
            }
        }

        public async Task<bool> DeleteProduct(int id)
        {
            var products = await _productRepository.GetAllProducts();

            var product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                throw new KeyNotFoundException("Product not found.");
            }

            bool isProductUsed = await _productOrderValidationService.IsProductUsed(id);

            if (isProductUsed)
            {
                throw new ArgumentException("Cannot delete this product because it is associated with an existing order.");
            }

            return await _productRepository.DeleteProduct(product);
        }
    }
}