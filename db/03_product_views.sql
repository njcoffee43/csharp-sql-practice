/*
  Fills dbo.ProductViews with 200,000 rows for Module 05 (indexes and execution plans).

  The rows are generated with arithmetic instead of NEWID() or RAND(), so every database
  gets exactly the same data and the tests can rely on it.
*/

SET NOCOUNT ON;

TRUNCATE TABLE dbo.ProductViews;

WITH Numbers AS (
    SELECT TOP (200000) CAST(ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS bigint) AS N
    FROM sys.all_objects AS a
    CROSS JOIN sys.all_objects AS b
)
INSERT INTO dbo.ProductViews (ProductId, CustomerId, ViewedAt, Source)
SELECT
    CAST((N * 7919) % 21 + 1 AS int),
    CASE WHEN N % 3 = 0 THEN NULL ELSE CAST((N * 104729) % 15 + 1 AS int) END,
    DATEADD(MINUTE, CAST((N * 2654435761) % 1051200 AS int), CAST('2024-01-01' AS datetime2(0))),
    CHOOSE(CAST(N % 4 AS int) + 1, 'search', 'home', 'wishlist', 'ad')
FROM Numbers
ORDER BY N;
GO
