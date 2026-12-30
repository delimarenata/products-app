using Products.Domain;

namespace Products.Application;

public class NotFoundException(int id) : Exception($"Product {id} was not found.");
public class StockConflictException(int id) : Exception($"Insufficient stock or stock limit exceeded for product {id}.");

public class ProductService(IProductRepository repository)
{
    public async Task<IReadOnlyList<ProductResponse>> ListAsync(
        string? name = null, int? min = null, int? max = null, CancellationToken ct = default) =>
        (await repository.ListAsync(name, min, max, ct)).Select(ProductResponse.From).ToList();

    public async Task<ProductResponse> GetAsync(int id, CancellationToken ct = default) =>
        ProductResponse.From(await RequireAsync(id, ct));

    public async Task<ProductResponse> CreateAsync(CreateProductRequest r, CancellationToken ct = default)
    {
        var product = new Product
        {
            Name = r.Name.Trim(),
            Description = r.Description,
            Category = r.Category.Trim(),
            Price = r.Price,
            Stock = r.Stock
        };
        await repository.AddAsync(product, ct);
        return ProductResponse.From(product);
    }

    public async Task UpdateAsync(int id, UpdateProductRequest r, CancellationToken ct = default)
    {
        var product = await RequireAsync(id, ct);
        (product.Name, product.Description, product.Category, product.Price) =
            (r.Name.Trim(), r.Description, r.Category.Trim(), r.Price);
        await repository.SaveAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default) =>
        await repository.DeleteAsync(await RequireAsync(id, ct), ct);

    public Task<ProductResponse> AddStockAsync(int id, int quantity, CancellationToken ct = default) =>
        ChangeStockAsync(id, quantity, 1, ct);

    public Task<ProductResponse> DecrementStockAsync(int id, int quantity, CancellationToken ct = default) =>
        ChangeStockAsync(id, quantity, -1, ct);

    private async Task<ProductResponse> ChangeStockAsync(int id, int quantity, int sign, CancellationToken ct)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        if (await repository.TryChangeStockAsync(id, sign * quantity, ct))
            return await GetAsync(id, ct);

        await RequireAsync(id, ct);
        throw new StockConflictException(id);
    }

    private async Task<Product> RequireAsync(int id, CancellationToken ct) =>
        await repository.FindAsync(id, ct) ?? throw new NotFoundException(id);
}
