# Module 03: Dapper

Dapper is a thin layer over ADO.NET: you still write the SQL, and it handles parameters and maps rows to objects. Compare what you write here with Module 02.

Your file is [`DapperExercises.cs`](DapperExercises.cs).

```powershell
dotnet test --filter Module03
```

## The exercises

| | Task | Key idea |
|---|---|---|
| D01 | All genres | `QueryAsync<T>` |
| D02 | One product, or null | `QuerySingleOrDefaultAsync<T>`, aliasing columns to match a record |
| D03 | Products by a list of ids | List parameters: `WHERE ProductId IN @ids` |
| D04 | An order with its items | `QueryMultipleAsync`: two result sets in one round trip |
| D05 | Update many prices at once | Passing a collection to `ExecuteAsync`, inside a transaction |

## Things worth knowing

- **Mapping to records.** Dapper fills a positional record through its constructor. The column names must match the parameter names (case doesn't matter), and there must be exactly as many columns as parameters. Alias columns to fit: `g.Name AS Genre`.
- **Parameters.** Pass an object and Dapper turns its properties into parameters: `new { productId }` becomes `@productId`.
- **Lists.** `WHERE ProductId IN @ids` with `new { ids }` expands to `IN (@ids1, @ids2, ...)`. Write it the way Dapper documents it, without parentheses around `@ids`.
- **Collections in `ExecuteAsync`.** If the parameter object is a collection, Dapper runs the command once per element and returns the total rows affected.
- **Transactions.** Open the connection yourself, `BeginTransactionAsync`, and pass `transaction: tx` to every call.
- `.AsList()` turns Dapper's result into a `List<T>` without copying it when it's already a list.

## Hints

- **D04:** Read the header with `ReadSingleOrDefaultAsync<SomeRecord>()`, then the items with `ReadAsync<OrderDetailsItem>()`. `OrderDetails` has a list in it, so build that record yourself. A small private record for the header row helps.
- **D05:** If you compare the rows affected with `changes.Count`, you know whether every product existed.
