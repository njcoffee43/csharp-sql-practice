/*
  Q02 - Products released in 2024                        Practices: INNER JOIN, aliases, date ranges

  List the products released during 2024 with the name of their genre.

  Columns:  ProductName, GenreName, ReleaseDate
  Order by: ReleaseDate (oldest first)

  Check it: dotnet test --filter Q02
*/


SELECT p.Name AS ProductName, g.Name AS GenreName, p.ReleaseDate
FROM dbo.Products AS p
INNER JOIN dbo.Genres AS g
    ON g.GenreId = p.GenreId
WHERE p.ReleaseDate >= '2024-01-01'
  AND p.ReleaseDate <  '2025-01-01'
ORDER BY p.ReleaseDate;
