
# Products App

Full-stack product and stock management.

- **Backend:** .NET 10, ASP.NET Core, EF Core, SQL Server
- **Frontend:** Angular 22, signals, reactive forms, SCSS with BEM
- **Tests:** xUnit, Moq, SQLite in-memory, Vitest

## Requirements

.NET 10 SDK, Node.js 24 or later, and Docker.

## Run the backend

```bash
cd backend
cp .env.example .env    # then set a strong SA_PASSWORD in .env
docker compose up -d    # wait about 30s for SQL Server
set -a; source .env; set +a
export ConnectionStrings__Default="Server=localhost,1433;Database=Products;User Id=sa;Password=$SA_PASSWORD;TrustServerCertificate=True"
ASPNETCORE_ENVIRONMENT=Development dotnet run --project src/Products.Api --urls http://localhost:5080
```

Migrations and seed data are applied on startup in Development.
Swagger UI: http://localhost:5080/swagger

## Run the frontend

```bash
cd frontend
npm install
npm start    # http://localhost:4200
```

## Tests

```bash
(cd backend && dotnet test)
(cd frontend && npx ng test --watch=false)
```

## Design decisions

- Backend layers: Domain, Application, Infrastructure and API.
- Frontend organised by feature: data access, components and page.
- Six-digit IDs come from a SQL Server sequence, safe across multiple instances.
- Stock changes use a single conditional UPDATE, so stock never goes negative.
- PUT does not change stock; dedicated endpoints do.

## Security notes

- No real secrets in source control; credentials live in an untracked `.env`.
- `sa` and `TrustServerCertificate` are for local development only.

## Next steps

- API integration tests and a CI pipeline.
- Authentication and authorization.
- Pagination for the product list.
  EOF
