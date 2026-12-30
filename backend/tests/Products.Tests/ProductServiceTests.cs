using Moq;
using Products.Application;
using Products.Domain;
using Xunit;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repository = new();
    private ProductService Service => new(_repository.Object);

    [Fact]
    public async Task Get_unknown_product_throws() =>
        await Assert.ThrowsAsync<NotFoundException>(() => Service.GetAsync(1));

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task Non_positive_quantity_is_rejected(int quantity)
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => Service.AddStockAsync(1, quantity));
        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Decrement_beyond_stock_is_a_conflict()
    {
        _repository.Setup(r => r.FindAsync(1, default))
            .ReturnsAsync(new Product { Id = 1, Name = "A", Category = "B", Stock = 1 });
        await Assert.ThrowsAsync<StockConflictException>(() => Service.DecrementStockAsync(1, 2));
    }
}
