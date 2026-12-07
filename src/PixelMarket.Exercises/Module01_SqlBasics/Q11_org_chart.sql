/*
  Q11 - Who reports to Marcus?                                   Practices: recursive CTEs

  List everyone who reports to Marcus Hale, directly or through someone else, with their level:
  1 = reports to Marcus directly, 2 = reports to someone at level 1, and so on.
  Find Marcus by his name. Don't hard-code his EmployeeId.

  Columns:  FullName, Title, Level
  Order by: Level, then FullName

  Check it: dotnet test --filter Q11
*/

