using Microsoft.AspNetCore.Mvc;
using Products.Application;

namespace Products.Api;

[ApiController]
[Route("api/products")]
public class ProductsController(ProductService service) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<ProductResponse>> List(CancellationToken ct) => service.ListAsync(ct: ct);

    [HttpGet("search")]
    public Task<IReadOnlyList<ProductResponse>> Search([FromQuery] string name, CancellationToken ct) =>
        service.ListAsync(name, ct: ct);

    [HttpGet("stock-level")]
    public async Task<ActionResult<IReadOnlyList<ProductResponse>>> StockLevel(
        [FromQuery] int? min, [FromQuery] int? max, CancellationToken ct)
    {
        if (min is null || max is null || min < 0 || min > max)
            return Problem("Provide min and max with 0 <= min <= max.", statusCode: 400);
        return Ok(await service.ListAsync(min: min, max: max, ct: ct));
    }

    [HttpGet("{id:int}")]
    public Task<ProductResponse> Get(int id, CancellationToken ct) => service.GetAsync(id, ct);

    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create(CreateProductRequest request, CancellationToken ct)
    {
        var created = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateProductRequest request, CancellationToken ct)
    {
        await service.UpdateAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpPost("{id:int}/add-to-stock/{quantity:int}")]
    public Task<ProductResponse> AddStock(int id, int quantity, CancellationToken ct) =>
        service.AddStockAsync(id, quantity, ct);

    [HttpPost("{id:int}/decrement-stock/{quantity:int}")]
    public Task<ProductResponse> DecrementStock(int id, int quantity, CancellationToken ct) =>
        service.DecrementStockAsync(id, quantity, ct);
}
