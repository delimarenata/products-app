using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Products.Application;

namespace Products.Api;

public class ExceptionHandler(IProblemDetailsService problems) : IExceptionHandler
{
    public ValueTask<bool> TryHandleAsync(HttpContext context, Exception ex, CancellationToken ct)
    {
        var (status, title) = ex switch
        {
            NotFoundException => (404, ex.Message),
            StockConflictException => (409, ex.Message),
            ArgumentOutOfRangeException => (400, "Quantity must be greater than zero."),
            _ => (500, "An unexpected error occurred.")
        };
        context.Response.StatusCode = status;
        return problems.TryWriteAsync(new() { HttpContext = context, ProblemDetails = new ProblemDetails { Status = status, Title = title } });
    }
}
