/*
  Q01 - Cheap active products                                Practices: SELECT, WHERE, ORDER BY

  List every product that is not discontinued and costs less than 20.00.

  Columns:  Name, Price
  Order by: Price (lowest first), then Name

  Check it: dotnet test --filter Q01
*/


SELECT p.Name, p.Price
FROM dbo.Products AS p
WHERE p.IsDiscontinued = 0
  AND p.Price < 20.00
ORDER BY p.Price, p.Name;
