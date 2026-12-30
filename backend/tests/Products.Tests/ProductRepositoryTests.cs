using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Products.Infrastructure;
using Xunit;

// SQLite in-memory is used for tests only.
public class ProductRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly AppDbContext _db;

    public ProductRepositoryTests()
    {
        _connection.Open();
        _db = new(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options);
        _db.Database.EnsureCreated();
    }

    [Theory]
    [InlineData(-4, true, 0)]
    [InlineData(-5, false, 4)]
    public async Task Stock_never_goes_negative(int delta, bool expected, int stock)
    {
        var repository = new ProductRepository(_db);
        Assert.Equal(expected, await repository.TryChangeStockAsync(100003, delta, default));
        Assert.Equal(stock, (await repository.FindAsync(100003, default))!.Stock);
    }

    [Fact]
    public async Task Search_matches_part_of_the_name() =>
        Assert.Equal(2, (await new ProductRepository(_db).ListAsync("Lens", null, null, default))
            .Count(p => p.Category == "Lenses"));

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }
}
