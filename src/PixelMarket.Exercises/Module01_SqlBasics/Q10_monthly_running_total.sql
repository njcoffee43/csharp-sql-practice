/*
  Q10 - Monthly revenue with a running total                   Practices: SUM() OVER (ORDER BY ...)

  For orders placed in 2025, show the Shipped revenue for each month and a running total for the year
  so far. Revenue = the sum of Quantity * UnitPrice. Only include months that had Shipped revenue.

  Columns:  OrderMonth (1 to 12), Revenue, RunningTotal
  Order by: OrderMonth

  Check it: dotnet test --filter Q10
*/

