using Microsoft.EntityFrameworkCore;
using Products.Domain;

namespace Products.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        var product = builder.Entity<Product>();
        product.Property(p => p.Name).HasMaxLength(100);
        product.Property(p => p.Description).HasMaxLength(500);
        product.Property(p => p.Category).HasMaxLength(50);
        product.Property(p => p.Price).HasPrecision(18, 2);

        // A database sequence is shared by every API instance, so IDs never collide.
        if (Database.IsSqlServer())
        {
            builder.HasSequence<int>("ProductIds").StartsAt(100100).HasMax(999999);
            product.Property(p => p.Id).HasDefaultValueSql("NEXT VALUE FOR ProductIds");
        }

        product.HasData(
            new Product { Id = 100001, Name = "Single Vision Lens", Category = "Lenses", Price = 49.90m, Stock = 120 },
            new Product { Id = 100002, Name = "Progressive Lens", Category = "Lenses", Price = 189.00m, Stock = 35 },
            new Product { Id = 100003, Name = "Lens Cleaning Kit", Category = "Accessories", Price = 9.50m, Stock = 4 });
    }
}
