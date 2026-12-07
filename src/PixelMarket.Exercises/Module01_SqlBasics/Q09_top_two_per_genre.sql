/*
  Q09 - Top two per genre                       Practices: window functions, ROW_NUMBER, PARTITION BY

  For each genre, find its two best-selling products by units sold in Shipped orders.
  If two products sold the same number of units, the one whose name comes first alphabetically ranks higher.
  Only include products that sold at least one unit.

  Columns:  GenreName, ProductName, UnitsSold, RankInGenre (1 or 2)
  Order by: GenreName, then RankInGenre

  Check it: dotnet test --filter Q09
*/

