# Module 05: Indexes and execution plans

`ProductViews` has 200,000 rows and only its clustered primary key. Here you make queries against it fast, and the tests check your work by reading the **execution plan** SQL Server picks, not by timing anything.

```powershell
dotnet test --filter Module05
```

## The exercises

| File | Task |
|---|---|
| I01 | Write one `CREATE INDEX` so a hot query becomes a single seek: no lookup, no sort |
| I02 | Rewrite a query that hides its column inside functions, so it can seek |

## Looking at plans yourself

Try the queries in the playground database (`PixelMarket`) before you run the tests:

- In SSMS, open a query on `PixelMarket` and press **Ctrl+L** for the estimated plan, or turn on **Include Actual Execution Plan** (Ctrl+M) and run the query with F5. Hover over an operator to see its details, such as Seek Predicates.
- One method that works in any tool: run `SET STATISTICS IO ON;` before a query, then read the **logical reads** in the Messages output. Fewer is better. Compare the number before and after your index.
- To experiment, create indexes in the playground and drop them with `DROP INDEX IX_Name ON dbo.ProductViews;`, or rerun `dotnet run --project src/PixelMarket.Database -- reset`.

## Things worth knowing

- **Clustered index:** the table itself, sorted by its key (here `ViewId`). **Nonclustered index:** a separate, sorted copy of some columns, plus a pointer back to the clustered key.
- **Seek vs scan:** a seek jumps to the matching range of an index. A scan reads all of it.
- **Key Lookup:** a nonclustered index found the rows but doesn't hold every column the query needs, so SQL Server goes back to the clustered index once per row. `INCLUDE (...)` adds columns to the index's leaf level without making them part of the key.
- **Key order matters.** An index on `(A, B)` is sorted by A, then by B within each A. Put equality filters first, then the range or `ORDER BY` column.
- **Sargable** means "Search ARGument ABLE": the predicate leaves the column bare, so SQL Server can seek on it. `WHERE YEAR(ViewedAt) = 2025` has to compute `YEAR` for every row, while `WHERE ViewedAt >= '2025-01-01' AND ViewedAt < '2026-01-01'` can seek.

## Hints

- **I01:** Ask three questions. Which column does the query filter with `=`? Which one does it filter with a range and sort by? Which one does it only read?
- **I02:** Half-open ranges (`>=` start, `<` the day after the end) are exact for `datetime2` values that have a time part. `BETWEEN '2025-03-01' AND '2025-03-31'` misses most of March 31.
