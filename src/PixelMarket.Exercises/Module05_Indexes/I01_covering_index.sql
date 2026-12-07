/*
  I01 - Make a query seek                       Practices: nonclustered indexes, key order, INCLUDE

  The product page runs this query thousands of times a day:

      SELECT ViewedAt, Source
      FROM dbo.ProductViews
      WHERE ProductId = 7
        AND ViewedAt >= '2025-06-01' AND ViewedAt < '2025-07-01'
      ORDER BY ViewedAt;

  ProductViews has 200,000 rows and only its clustered primary key, so SQL Server reads the whole table.

  Write ONE CREATE INDEX statement below so that the plan for that query:
    - uses an Index Seek on your new index,
    - has no Key Lookup (your index holds every column the query needs),
    - has no Sort (your index already returns the rows in ViewedAt order).

  The test drops every nonclustered index on ProductViews, runs this script, then reads the plan.

  Check it: dotnet test --filter I01
*/

