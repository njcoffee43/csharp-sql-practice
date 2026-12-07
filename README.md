# C#/SQL Practice & Refresher Project

A hands-on refresher for SQL Server and data access in C#. You write raw SQL first, then ADO.NET, Dapper and EF Core code, then indexes. Every exercise comes with failing xUnit tests, and an exercise is done when its tests pass.

All the exercises use **PixelMarket**, a small online shop that sells video games. Its tables hold genres, products, customers, orders, reviews and employees, plus a 200,000-row log of product page views for the indexing module.

## What you need

| Tool | Check it with | Notes |
|---|---|---|
| .NET 8 SDK or newer | `dotnet --list-sdks` | |
| SQL Server LocalDB | `sqllocaldb info` | Should list `MSSQLLocalDB`. It's installed with Visual Studio, or on its own with SQL Server Express. |
| VS Code | | Open the folder and accept the recommended extensions: **C# Dev Kit** and **SQL Server (mssql)**. |

## Getting started

```powershell
dotnet run --project src/PixelMarket.Database
```

That creates the `PixelMarket` database on LocalDB. It's your playground: connect to it from VS Code with the **PixelMarket (LocalDB)** connection in the SQL Server sidebar, and run any query you like.

```powershell
dotnet test
```

On a fresh checkout, 11 tests pass: the setup checks, plus the parts of two "fix this code" exercises that already work. The other 48 fail until you solve them.

## The modules

Work through them in order. Each folder has a README with the tasks, background and hints.

| # | Module | What you practice | Where you work |
|---|---|---|---|
| 01 | [SQL basics](src/PixelMarket.Exercises/Module01_SqlBasics/README.md) | Joins, grouping, subqueries, CTEs, window functions, recursion | 14 `.sql` files |
| 02 | [ADO.NET](src/PixelMarket.Exercises/Module02_AdoNet/README.md) | Connections, commands, readers, parameters, SQL injection, transactions | `AdoNetExercises.cs` |
| 03 | [Dapper](src/PixelMarket.Exercises/Module03_Dapper/README.md) | Mapping to records, list parameters, multiple result sets, batch updates | `DapperExercises.cs` |
| 04 | [EF Core](src/PixelMarket.Exercises/Module04_EfCore/README.md) | LINQ to SQL, projections, GroupBy, N+1 queries, adding an entity, bulk updates | `EfCoreExercises.cs` |
| 05 | [Indexes](src/PixelMarket.Exercises/Module05_Indexes/README.md) | Execution plans, covering indexes, key order, sargable queries | 2 `.sql` files |
| 06 | [Capstone](src/PixelMarket.Exercises/Module06_Capstone/README.md) | A small Web API that pulls it all together | A project you create |

## Running tests

```powershell
dotnet test --filter Module02
```

```powershell
dotnet test --filter Q07
```

The filter matches any part of a test's name, so it can be a module (`Module03`), an exercise (`Q07`, `A05`, `E03`) or anything else. In VS Code you can also use the **Testing** sidebar, or **Terminal → Run Task → Run tests matching...**.

- The tests build their own database, `PixelMarket_Tests`, from scratch on every run, so nothing you do in the playground can break them.
- The `.sql` exercises are read straight from disk, so you don't need to rebuild after editing one.
- If you changed data in the playground and want it back, run `dotnet run --project src/PixelMarket.Database -- reseed`. To start completely fresh, use `reset`.

## The data

| Table | Rows | Notes |
|---|---|---|
| `Genres` | 6 | Horror has no products yet |
| `Products` | 21 | `Price`, `ReleaseDate`, `StockQuantity`, `IsDiscontinued` |
| `Customers` | 15 | Two have never ordered |
| `Orders` | 42 | `Status` is `Pending`, `Shipped` or `Cancelled` |
| `OrderItems` | 68 | `UnitPrice` is what the customer paid, which can differ from today's price |
| `Reviews` | 32 | `Rating` is a `tinyint` from 1 to 5; one review per customer per product |
| `Employees` | 11 | `ManagerId` points at another employee |
| `ProductViews` | 200,000 | Only its clustered primary key: indexing it is Module 05 |

The scripts are in [`db/`](db): `01_schema.sql`, `02_seed.sql` and `03_product_views.sql`.

## Using a different SQL Server

LocalDB is the default. To use Docker or a full SQL Server instead, set `PIXELMARKET_SQL` to a connection string without a database name:

```powershell
$env:PIXELMARKET_SQL = "Server=localhost,1433;User Id=sa;Password=<your-password>;TrustServerCertificate=true"
```

## Layout

```
db/                          schema, seed data and the ProductViews generator
src/PixelMarket.Exercises/   everything you edit, one folder per module
src/PixelMarket.Database/    DbTool: creates and resets the databases (provided)
tests/PixelMarket.Tests/     the tests, one class per module
```

The project targets .NET 8. To move to a newer .NET, change `TargetFramework` in `Directory.Build.props`, and move the EF Core package to the matching major version.
