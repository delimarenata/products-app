using Products.Domain;

namespace Products.Application;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> ListAsync(string? name, int? min, int? max, CancellationToken ct);
    Task<Product?> FindAsync(int id, CancellationToken ct);
    Task AddAsync(Product product, CancellationToken ct);
    Task SaveAsync(CancellationToken ct);
    Task DeleteAsync(Product product, CancellationToken ct);
    /// <summary>Atomically applies the delta. False if the result would be out of range or the product is missing.</summary>
    Task<bool> TryChangeStockAsync(int id, int delta, CancellationToken ct);
}
