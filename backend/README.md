# Products API

## Run locally (.NET 10 SDK and Docker required)

```bash
cp .env.example .env
docker compose up -d
dotnet new sln -n Products                      # first time only
dotnet sln add src/*/*.csproj tests/*/*.csproj  # first time only
dotnet tool install -g dotnet-ef                # first time only
export ConnectionStrings__Default='Server=localhost,1433;Database=Products;User Id=sa;Password=ChangeMe_123!;TrustServerCertificate=True'
dotnet ef migrations add InitialCreate -p src/Products.Infrastructure -s src/Products.Api   # first time only
ASPNETCORE_ENVIRONMENT=Development dotnet run --project src/Products.Api --urls http://localhost:5080
dotnet test
```

## Design decisions

- Layers: Domain, Application (use cases, DTOs, ports), Infrastructure (EF Core), Api (HTTP).
- IDs come from a SQL Server sequence (6 digits, safe across instances; gaps are possible).
- Stock changes are one conditional UPDATE, so concurrent requests cannot oversell.
- PUT does not change stock; use the stock endpoints.
- SQL Server at runtime; SQLite in-memory only in tests.
