# Module 04: EF Core

EF Core turns LINQ into SQL. It saves a lot of typing, as long as you know what SQL it produces. Some tests here count the SQL commands your code sends, so an answer that's right but slow still fails.

Your files:

- [`EfCoreExercises.cs`](EfCoreExercises.cs): the exercises.
- [`PixelMarketContext.cs`](PixelMarketContext.cs) and [`Entities.cs`](Entities.cs): the model of the existing tables. `Reviews` is missing, and adding it is part of E04.

The database already exists, so this module uses no migrations: the model only has to describe the tables correctly.

```powershell
dotnet test --filter Module04
```

## The exercises

| | Task | Key idea |
|---|---|---|
| E01 | Active products in a genre | Navigation properties in `Where`, projecting with `Select` |
| E02 | Revenue per genre | `GroupBy` that runs in SQL |
| E03 | Fix the order summaries | It already works, with 43 queries. Make it 1. |
| E04 | Top-rated products | Add the `Review` entity, then `GroupBy` + `Average` |
| E05 | Add a review | Validating input, `Add` + `SaveChangesAsync`, handling duplicates |
| E06 | Discontinue unsold products | `ExecuteUpdateAsync`: one `UPDATE`, no loading |

## Things worth knowing

- **See the SQL.** Call `.ToQueryString()` on a query to print its SQL without running it. When a test fails on the command count, its message shows the first SQL command your code sent.
- **Projection.** `Select(p => new ProductSummary(p.ProductId, p.Name, p.Genre.Name, p.Price))` makes EF join `Genres` and read only those four columns. You don't need `Include` when you project.
- **Tracking.** Queries that only read can use `.AsNoTracking()`, which skips the change tracker.
- **N+1.** Running a query inside a loop over another query's results means one query per row. `Include` loads related rows in the same query, and a projection with `o.Items.Sum(...)` lets SQL do the work.
- **Ordering after a projection.** EF can't translate `OrderBy(r => r.Revenue)` when `r` was built with a record *constructor*. Order on an anonymous type first, then project into the record.
- **Adding an entity.** A class with properties matching the columns, plus `public DbSet<Review> Reviews => Set<Review>();` in the context. Conventions handle the rest: the table name comes from the DbSet, and the key from `ReviewId`. A `tinyint` column maps to `byte`.
- **Bulk updates.** `ExecuteUpdateAsync(s => s.SetProperty(p => p.IsDiscontinued, true))` runs one `UPDATE` on the server and returns the row count. It bypasses the change tracker.

## Hints

- **E02:** The test checks that the SQL contains `GROUP BY`. If you call `ToListAsync()` before grouping, the grouping happens in memory.
- **E04:** In Q14 you saw that SQL Server's `AVG` over an integer column returns an integer. EF Core guards against that for you: run `.ToQueryString()` on your query and find the `CAST` it adds. Raw SQL (Modules 01 to 03) gets no such help.
- **E05:** `DbUpdateException` isn't an `InvalidOperationException`. Either check with `AnyAsync` first, or catch the exception and throw the one the test expects.
- **E06:** "Has never been part of a Shipped order" is `!p.OrderItems.Any(i => i.Order.Status == "Shipped")`.
