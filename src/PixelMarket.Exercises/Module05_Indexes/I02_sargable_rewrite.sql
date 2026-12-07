/*
  I02 - Let the query use the index                    Practices: sargable predicates, date ranges

  The test creates this index before it checks your query:

      CREATE INDEX IX_ProductViews_ViewedAt ON dbo.ProductViews (ViewedAt);

  The query below counts the views from March 2025. It returns the right number, but it wraps the
  ViewedAt column in functions, so SQL Server can't seek on the index and has to scan all of it.

  Rewrite it so that it:
    - still returns one column named Views with the same count,
    - gets an Index Seek on IX_ProductViews_ViewedAt.

  Check it: dotnet test --filter I02
*/

SELECT COUNT(*) AS Views
FROM dbo.ProductViews
WHERE YEAR(ViewedAt) = 2025 AND MONTH(ViewedAt) = 3;
