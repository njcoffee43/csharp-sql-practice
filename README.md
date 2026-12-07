# C#/SQL Practice & Refresher Project

A hands-on refresher for SQL Server and data access in C#. You write raw SQL first, then ADO.NET, Dapper and EF Core code, then indexes. Every exercise comes with failing xUnit tests, and an exercise is done when its tests pass. In Module 06 it flips: the code is given, and you write the xUnit tests.

All the exercises use **PixelMarket**, a small online shop that sells video games. Its tables hold genres, products, customers, orders, reviews and employees, plus a 200,000-row log of product page views for the indexing module.

## What you need

| Tool | Check it with | Notes |
|---|---|---|
| .NET 8 SDK or newer | `dotnet --list-sdks` | |
| SQL Server LocalDB | `sqllocaldb info` | Should list `MSSQLLocalDB`. It's installed with Visual Studio, or on its own with SQL Server Express. |
| VS Code | | Open the folder and accept the recommended extensions: **C# Dev Kit** and **SQL Server (mssql)**. |
| SQL Server Management Studio | | Optional, free. For browsing the database: `winget install Microsoft.SQLServerManagementStudio.22` |

## Getting started

```powershell
dotnet run --project src/PixelMarket.Database
```

That creates the `PixelMarket` database on LocalDB. It's your playground for trying queries.

To run SQL against it, open any `.sql` file in VS Code and press **Ctrl+Shift+B**. The results print in the terminal panel. That's the same as running:

```powershell
dotnet run --project src/PixelMarket.Database -- query path/to/file.sql
```

To browse the tables and watch data change, use **SQL Server Management Studio (SSMS)**, Microsoft's free database tool. See [Looking at the database](#looking-at-the-database) below.

## Seeing your C# change the database

The tests use their own database (`PixelMarket_Tests`) and put its data back after every test, so you never see their changes. To watch your own code work:

1. Open [`src/PixelMarket.Playground/Program.cs`](src/PixelMarket.Playground/Program.cs). It's a scratch console app pointed at the `PixelMarket` database.
2. Uncomment an example once you've finished that exercise (or write your own code), then run it with **Terminal → Run Task → Run playground**, or:
   ```powershell
   dotnet run --project src/PixelMarket.Playground
   ```
3. Refresh the table in SSMS and look at what changed.
4. Put the data back with **Run Task → Reload playground seed data**, or `dotnet run --project src/PixelMarket.Database -- reseed`.

The playground also prints every SQL command EF Core sends, so you can see what your LINQ turned into.

```powershell
dotnet test
```

On a fresh checkout, 11 tests in `PixelMarket.Tests` pass: the setup checks, plus the parts of two "fix this code" exercises that already work. The other 48 fail until you solve them. `PixelMarket.MyTests` holds the tests you write in Module 06, and starts with one example that passes.

## The modules

Work through them in order. Each folder has a README with the tasks, background and hints.

| # | Module | What you practice | Where you work |
|---|---|---|---|
| 01 | [SQL basics](src/PixelMarket.Exercises/Module01_SqlBasics/README.md) | Joins, grouping, subqueries, CTEs, window functions, recursion | 14 `.sql` files |
| 02 | [ADO.NET](src/PixelMarket.Exercises/Module02_AdoNet/README.md) | Connections, commands, readers, parameters, SQL injection, transactions | `AdoNetExercises.cs` |
| 03 | [Dapper](src/PixelMarket.Exercises/Module03_Dapper/README.md) | Mapping to records, list parameters, multiple result sets, batch updates | `DapperExercises.cs` |
| 04 | [EF Core](src/PixelMarket.Exercises/Module04_EfCore/README.md) | LINQ to SQL, projections, GroupBy, N+1 queries, adding an entity, bulk updates | `EfCoreExercises.cs` |
| 05 | [Indexes](src/PixelMarket.Exercises/Module05_Indexes/README.md) | Execution plans, covering indexes, key order, sargable queries | 2 `.sql` files |
| 06 | [Writing tests](src/PixelMarket.Exercises/Module06_Testing/README.md) | Facts, theories, exceptions, fixtures, database integration tests, graded by mutation testing | `tests/PixelMarket.MyTests` |
| 07 | [Capstone](src/PixelMarket.Exercises/Module07_Capstone/README.md) | A small Web API that pulls it all together | A project you create |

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

## Looking at the database

### SSMS (recommended)

1. Open **SQL Server Management Studio**. In the **Connect to Server** window, use:
   - **Server name:** `(localdb)\MSSQLLocalDB`
   - **Authentication:** Windows Authentication
   - **Trust server certificate:** checked (on the Encryption or Security setting, if shown)
2. In **Object Explorer**, expand **Databases → PixelMarket → Tables**.
3. Right-click a table → **Select Top 1000 Rows** to see its data. **New Query** (toolbar) opens an editor; **F5** runs it.
4. In Module 05, **Display Estimated Execution Plan** (Ctrl+L) and **Include Actual Execution Plan** (Ctrl+M) draw the plans the tests check.

`PixelMarket_Tests` shows up there too. It's rebuilt on every test run, so don't keep anything in it.

### The SQL Server extension in VS Code

This is optional; Ctrl+Shift+B and SSMS cover the same ground. In the SQL Server sidebar, choose **Add connection** and enter:

| Field | Value |
|---|---|
| Server name | `(localdb)\MSSQLLocalDB` |
| Authentication type | Windows Authentication |
| Database name | `PixelMarket` |
| Trust server certificate | checked |

Some versions of the extension can't start LocalDB, and fail with "error: 50 ... SQL Server process failed to start" even when LocalDB works everywhere else. If that happens:

1. Run `sqllocaldb info MSSQLLocalDB` and copy the **Instance pipe name** (it starts with `np:\\.\pipe\LOCALDB#`). If the state is Stopped, run `sqllocaldb start MSSQLLocalDB` first.
2. Use that pipe name as the server name.

The pipe name changes whenever LocalDB restarts, so repeat these steps when the connection stops working.

## Using a different SQL Server

LocalDB is the default. To use Docker or a full SQL Server instead, set `PIXELMARKET_SQL` to a connection string without a database name:

```powershell
$env:PIXELMARKET_SQL = "Server=localhost,1433;User Id=sa;Password=<your-password>;TrustServerCertificate=true"
```

## Layout

```
db/                            schema, seed data and the ProductViews generator
src/PixelMarket.Exercises/     everything you edit, one folder per module
src/PixelMarket.Database/      DbTool: creates and resets the databases, runs .sql files (provided)
src/PixelMarket.Playground/    your scratch console app, pointed at the PixelMarket database
tests/PixelMarket.Tests/       the tests, one class per module
tests/PixelMarket.MyTests/     your own tests for Module 06
tests/PixelMarket.TestGrader/  grades your Module 06 tests against planted bugs (provided)
```

The project targets .NET 8. To move to a newer .NET, change `TargetFramework` in `Directory.Build.props`, and move the EF Core package to the matching major version.
