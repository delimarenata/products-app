# Products API

Setup and run instructions are in the [root README](../README.md).

## Structure

- `Products.Domain`: entities.
- `Products.Application`: use cases, request/response contracts and repository interface.
- `Products.Infrastructure`: EF Core, repository and migrations.
- `Products.Api`: controllers, error handling and configuration.

## Endpoints (under `/api/products`)

| Method | Route                              | Purpose                    |
| ------ | ---------------------------------- | -------------------------- |
| GET    | `/`                                | List products              |
| GET    | `/{id}`                            | Get one product            |
| POST   | `/`                                | Create                     |
| PUT    | `/{id}`                            | Update details (not stock) |
| DELETE | `/{id}`                            | Delete                     |
| POST   | `/{id}/add-to-stock/{quantity}`    | Add stock                  |
| POST   | `/{id}/decrement-stock/{quantity}` | Remove stock               |
| GET    | `/search?name=`                    | Search by name             |
| GET    | `/stock-level?min=&max=`           | Filter by stock range      |

Errors use Problem Details: 400 (invalid input), 404 (not found), 409 (stock conflict).

## New migration

`dotnet ef migrations add <Name> -p src/Products.Infrastructure -s src/Products.Api`
