using System.ComponentModel.DataAnnotations;
using Products.Domain;

namespace Products.Application;

public record CreateProductRequest(
    [Required, StringLength(100)] string Name,
    [StringLength(500)] string? Description,
    [Required, StringLength(50)] string Category,
    [Range(0.01, 1_000_000)] decimal Price,
    [Range(0, int.MaxValue)] int Stock);

// Stock is deliberately absent: it only changes through the atomic stock endpoints.
public record UpdateProductRequest(
    [Required, StringLength(100)] string Name,
    [StringLength(500)] string? Description,
    [Required, StringLength(50)] string Category,
    [Range(0.01, 1_000_000)] decimal Price);

public record ProductResponse(int Id, string Name, string? Description, string Category, decimal Price, int Stock)
{
    public static ProductResponse From(Product p) => new(p.Id, p.Name, p.Description, p.Category, p.Price, p.Stock);
}
