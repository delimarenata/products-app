using Microsoft.EntityFrameworkCore;
using Products.Application;
using Products.Domain;

namespace Products.Infrastructure;

public class ProductRepository(AppDbContext db) : IProductRepository
{
    public async Task<IReadOnlyList<Product>> ListAsync(string? name, int? min, int? max, CancellationToken ct)
    {
        var query = db.Products.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(name)) query = query.Where(p => p.Name.Contains(name));
        if (min is not null) query = query.Where(p => p.Stock >= min);
        if (max is not null) query = query.Where(p => p.Stock <= max);
        return await query.OrderBy(p => p.Name).ToListAsync(ct);
    }

    public Task<Product?> FindAsync(int id, CancellationToken ct) =>
        db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task AddAsync(Product product, CancellationToken ct)
    {
        db.Products.Add(product);
        return db.SaveChangesAsync(ct);
    }

    public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);

    public Task DeleteAsync(Product product, CancellationToken ct)
    {
        db.Products.Remove(product);
        return db.SaveChangesAsync(ct);
    }

    // Single conditional UPDATE: no read-modify-write race between instances.
    public async Task<bool> TryChangeStockAsync(int id, int delta, CancellationToken ct) =>
        await db.Products
            .Where(p => p.Id == id && (long)p.Stock + delta >= 0 && (long)p.Stock + delta <= int.MaxValue)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock + delta), ct) == 1;
}
