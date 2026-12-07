# Module 02: ADO.NET

ADO.NET (`Microsoft.Data.SqlClient`) is the layer that Dapper and EF Core both sit on. Writing it by hand once makes the other two much easier to understand, and to debug.

Your file is [`AdoNetExercises.cs`](AdoNetExercises.cs). The class receives a connection string; each method opens its own connection.

```powershell
dotnet test --filter Module02
```

## The exercises

| | Task | Key idea |
|---|---|---|
| A01 | Count active products | `ExecuteScalarAsync` |
| A02 | Products in a genre | `ExecuteReaderAsync` and mapping rows to records |
| A03 | Add a customer | `INSERT ... OUTPUT INSERTED.CustomerId`, turning a `SqlException` into your own exception |
| A04 | Fix the customer lookup | It already works, but it's open to SQL injection. Parameterize it. |
| A05 | Place an order | A transaction that spans several commands |

## Things worth knowing

- **Connection lifetime.** Open a connection late and dispose it early: `await using var connection = new SqlConnection(cs);`. Disposing doesn't really close the connection; it goes back to a pool, so opening one per method is cheap.
- **Parameters.** `command.Parameters.Add("@email", SqlDbType.NVarChar, 254).Value = email;` sets the type and size explicitly. `AddWithValue` guesses the type from the .NET value, which sometimes picks the wrong one (for example `nvarchar` against a `varchar` column) and can stop SQL Server from using an index.
- **Reading values.** `reader.GetInt32(0)`, `reader.GetString(1)`, `reader.GetDecimal(3)`, `reader.GetFieldValue<DateOnly>(5)`. Use `reader.IsDBNull(i)` before reading a column that can be `NULL`.
- **Unique constraint errors.** Breaking a unique constraint throws a `SqlException` whose `Number` is 2627 (constraint) or 2601 (unique index). Catch it with `catch (SqlException ex) when (ex.Number is 2627 or 2601)`.
- **Transactions.** `await using var tx = (SqlTransaction)await connection.BeginTransactionAsync();`, then pass `tx` to *every* command (`new SqlCommand(sql, connection, tx)`). Finish with `await tx.CommitAsync()`. If you dispose it without committing, it rolls back.

## Hints

- **A04:** Two tests fail before you change anything. Look at the SQL text the method builds for the email `liam.o'connor@example.com`. Escaping quotes yourself is not the fix.
- **A05:** Checking stock with a `SELECT` and then updating it leaves a gap where another order can take the same stock. A single `UPDATE ... SET StockQuantity = StockQuantity - @qty WHERE ProductId = @id AND StockQuantity >= @qty` either succeeds or changes 0 rows, and `OUTPUT INSERTED.Price` hands you the price at the same time.
