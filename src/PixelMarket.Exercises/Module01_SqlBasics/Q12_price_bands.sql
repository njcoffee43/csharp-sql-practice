/*
  Q12 - Price bands                                          Practices: CASE, ordering by an expression

  Count all products (discontinued ones too) in each price band:
    Budget   = under 15.00
    Standard = 15.00 up to, but not including, 40.00
    Premium  = 40.00 or more

  Columns:  PriceBand, ProductCount
  Order by: Budget, then Standard, then Premium (that order, not alphabetical)

  Check it: dotnet test --filter Q12
*/

