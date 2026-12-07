/*
  Q04 - What each customer spent                              Practices: GROUP BY, COUNT, SUM

  For each customer with at least one Shipped order, show how many Shipped orders they have and
  how much they spent on them. Spent = the sum of Quantity * UnitPrice over those orders' items.
  Ignore Pending and Cancelled orders.

  Columns:  CustomerId, ShippedOrders, TotalSpent
  Order by: TotalSpent (highest first), then CustomerId

  Before you run the test, check ShippedOrders for customer 1 by hand.

  Check it: dotnet test --filter Q04
*/

