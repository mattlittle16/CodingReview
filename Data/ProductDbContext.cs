using CodingTest.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodingTest.Data
{
    public class ProductDbContext : DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Product entity
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(255);
                entity.Property(e => e.Price)
                    .HasPrecision(18, 2);
                entity.HasIndex(e => e.Name)
                    .IsUnique();
            });

            // Seed data
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = Guid.Parse("efbcce07-a19f-4cbe-88d3-7af834911769"),
                    Name = "Default Product 1",
                    Price = 19.99m,
                    QuantityRemaining = 10
                },
                new Product
                {
                    Id = Guid.NewGuid(),
                    Name = "Default Product 2",
                    Price = 29.99m,
                    QuantityRemaining = 5
                },
                new Product
                {
                    Id = Guid.NewGuid(),
                    Name = "Default Product 3",
                    Price = 39.99m,
                    QuantityRemaining = 0
                }
            );
        }
    }
}
