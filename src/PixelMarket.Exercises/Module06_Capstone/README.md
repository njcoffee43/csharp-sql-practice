# Module 06: Capstone, a PixelMarket Web API

Nothing is set up for you in this one: creating the project, wiring dependency injection and writing the tests are all part of the exercise.

## The goal

Build an ASP.NET Core API over the PixelMarket database, with integration tests.

1. Create `src/PixelMarket.Api` (`dotnet new web`) and add it to the solution.
2. Create `tests/PixelMarket.Api.Tests` (xUnit) and test the API through `WebApplicationFactory<Program>`.
3. Pick your data access: reuse your Module 02 to 04 code, or write it fresh. Mixing is fine, for example EF Core for reads and Dapper for the order transaction.

## Endpoints

| Method and route | Returns |
|---|---|
| `GET /products?genre=RPG&page=1&pageSize=10` | Active products, ordered by name. `genre` is optional. |
| `GET /products/{id}` | One product, or `404` |
| `GET /customers/{id}/orders` | That customer's orders with units and totals, or `404` for an unknown customer |
| `POST /orders` | Body `{ "customerId": 13, "lines": [{ "productId": 7, "quantity": 1 }] }`. Responds `201 Created` with a `Location` header, `400` if there are no lines, or `409` if stock runs out. |
| `GET /reports/revenue-by-genre` | Shipped revenue per genre, highest first |
| `POST /products/{id}/reviews` | Responds `201`, `400` for a rating outside 1 to 5, or `409` for a second review by the same customer |

## Requirements

- Read the connection string from configuration (`appsettings.json` or user secrets), not from a constant.
- Return errors as `ProblemDetails` (`builder.Services.AddProblemDetails()`).
- Give the tests their own database. `DatabaseInstaller.CreateAsync("PixelMarket_ApiTests")` from `PixelMarket.Database` builds one, and `WebApplicationFactory` lets you swap the connection string.
- Have at least one test per endpoint, covering the error responses as well as the happy path.

## Stretch goals

- OpenAPI and a Swagger UI.
- Paging metadata (total count) in the response or in headers.
- A `rowversion` column on `Products` and optimistic concurrency on price updates.
- `GET /products/{id}/views/daily?from=&to=` over `ProductViews`, with the index that makes it fast.
- A health check endpoint that pings the database.
