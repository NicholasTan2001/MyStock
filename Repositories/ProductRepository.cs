using Microsoft.EntityFrameworkCore;
using ERPStockMovement.Data;
using ERPStockMovement.Models;
using ERPStockMovement.Repositories.Interfaces;
using Microsoft.Data.SqlClient;

namespace ERPStockMovement.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ProductDbContext _context;

        public ProductRepository(ProductDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllProducts()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<List<Product>> SearchProducts(string name)
        {
            return await _context.Products
                .Where(p => p.Name.StartsWith(name))
                .ToListAsync();
        }

        public async Task<Product> AddProduct(Product product)
        {
            try
            {
                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                return product;
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlException &&
                      (sqlException.Number == 2601 || sqlException.Number == 2627))
            {
                throw new ArgumentException("This product already exists.");
            }
        }

        public async Task<Product?> UpdateProduct(int id, ProductUpdateDto product)
        {
            var existingProduct = await _context.Products.FindAsync(id);

            if (existingProduct == null)
            {
                return null;
            }

            _context.Entry(existingProduct)
                .Property(p => p.RowVersion)
                .OriginalValue = product.RowVersion;

            existingProduct.Name = product.Name;
            existingProduct.Type = product.Type;
            existingProduct.Model = product.Model;
            existingProduct.Price = product.Price;
            existingProduct.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return existingProduct;
        }

        public async Task<Product?> UpdateInventoryId(int productId, int inventoryId)
        {
            var existingProduct = await _context.Products.FindAsync(productId);

            if (existingProduct == null)
            {
                return null;
            }

            existingProduct.InventoryId = inventoryId;

            await _context.SaveChangesAsync();

            return existingProduct;
        }

        public async Task<bool> DeleteProduct(Product product)
        {
            _context.Products.Remove(product);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}