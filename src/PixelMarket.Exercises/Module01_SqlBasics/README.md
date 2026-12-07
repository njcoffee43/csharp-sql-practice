# Module 01: SQL basics

Fourteen queries against the PixelMarket data, from a simple `WHERE` up to recursive CTEs. Each `.sql` file has its task in a comment at the top: the columns to return (names matter, so alias them) and the order of the rows. Write your query under the comment.

```powershell
dotnet test --filter Module01
```

## Working in VS Code

1. Run `dotnet run --project src/PixelMarket.Database` once to create the playground database.
2. Open an exercise file, write a query under the comment, and press **Ctrl+Shift+B**. It runs the whole file against the playground and prints the results in the terminal panel.
3. To explore the data, make a scratch file such as `scratch.sql` anywhere in the project, and run it the same way. Keep exploring queries out of the exercise files, because the test checks the last result the file returns.

Try your query until the rows look right, then run its test. (If you'd rather use the SQL Server extension, see the main README.)

## The exercises

| File | Topic |
|---|---|
| Q01 | `SELECT`, `WHERE`, `ORDER BY` with a tie-breaker |
| Q02 | `INNER JOIN`, column aliases, filtering on a date range |
| Q03 | Finding rows with no match: `LEFT JOIN ... IS NULL` or `NOT EXISTS` |
| Q04 | `GROUP BY` with `COUNT` and `SUM` across a join |
| Q05 | Keeping groups with zero rows |
| Q06 | Filtering groups with `HAVING` |
| Q07 | Correlated subqueries |
| Q08 | Common table expressions (`WITH`) |
| Q09 | `ROW_NUMBER()` with `PARTITION BY` |
| Q10 | Running totals with `SUM() OVER (ORDER BY ...)` |
| Q11 | Recursive CTEs over a hierarchy |
| Q12 | `CASE` expressions, and ordering by one |
| Q13 | Paging with `OFFSET` / `FETCH` |
| Q14 | `AVG` and data types |

## Hints

Read a hint only once you're stuck.

- **Q02:** `YEAR(ReleaseDate) = 2024` works, but `ReleaseDate >= '2024-01-01' AND ReleaseDate < '2025-01-01'` is the habit to build. Module 05 shows why.
- **Q03:** `NOT IN (SELECT CustomerId FROM Orders)` also works here, but it returns nothing at all if the subquery ever yields a `NULL`. `NOT EXISTS` doesn't have that trap.
- **Q04:** Joining `Orders` to `OrderItems` gives one row per *item*. Think about what `COUNT(*)` counts after that join.
- **Q05:** `COUNT(*)` counts rows, and a `LEFT JOIN` still produces one row for a genre with no products. `COUNT(column)` skips `NULL`s.
- **Q07:** The subquery can refer to the outer query's row: `WHERE p2.GenreId = p.GenreId`. As an alternative, try `AVG(Price) OVER (PARTITION BY GenreId)` in a CTE.
- **Q08:** A CTE can be referenced more than once in the statement that follows it.
- **Q09:** You can't use a window function in `WHERE`. Compute it in a CTE, then filter on it.
- **Q10:** Group by month first, then run the window over the grouped rows. `ROWS UNBOUNDED PRECEDING` makes the frame explicit.
- **Q11:** A recursive CTE has an anchor (the direct reports) `UNION ALL` a recursive part that joins `Employees` to the CTE itself.
- **Q12:** `ORDER BY CASE PriceBand WHEN 'Budget' THEN 1 ... END`.
- **Q13:** `OFFSET` counts rows to skip, not pages.
- **Q14:** What type does `AVG` return when its input is a `tinyint`? Run `SELECT AVG(Rating) FROM dbo.Reviews` and see. Then look at `CAST` and `ROUND`.
