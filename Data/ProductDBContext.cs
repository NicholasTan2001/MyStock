
using Microsoft.EntityFrameworkCore;
using ERPStockMovement.Models;

namespace ERPStockMovement.Data
{
    public class ProductDbContext : DbContext
    {
        public ProductDbContext(
            DbContextOptions<ProductDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>()
                .Property(p => p.CreatedAt)
                .HasDefaultValueSql("SYSUTCDATETIME()");

            modelBuilder.Entity<Product>()
            .HasIndex(p => new
            {
                p.Name,
                p.Type,
                p.Model
            })
            .IsUnique();

        }
    }
}
