using Microsoft.Data.SqlClient;
using PixelMarket.Exercises.Models;

namespace PixelMarket.Exercises.Module02_AdoNet;

/// <summary>
/// Module 02: plain ADO.NET. Connections, commands, readers, parameters and transactions, all by hand.
/// Tasks and hints: Module02_AdoNet/README.md. Run the tests: dotnet test --filter Module02
/// </summary>
public sealed class AdoNetExercises(string connectionString)
{
    /// <summary>
    /// A01: Return how many products are NOT discontinued.
    /// </summary>
    public Task<int> CountActiveProductsAsync()
    {
        throw new NotImplementedException("A01");
    }

    /// <summary>
    /// A02: Return every product in the genre with this name (discontinued ones too), ordered by product Name.
    /// Return an empty list if the genre doesn't exist.
    /// </summary>
    public Task<IReadOnlyList<ProductSummary>> GetProductsByGenreAsync(string genreName)
    {
        throw new NotImplementedException("A02");
    }

    /// <summary>
    /// A03: Insert a customer and return the new CustomerId. JoinedOn is today's date in UTC.
    /// If the email is already taken, throw <see cref="DuplicateEmailException"/>.
    /// </summary>
    public Task<int> AddCustomerAsync(NewCustomer customer)
    {
        throw new NotImplementedException("A03");
    }

    /// <summary>
    /// A04: This one already works for normal emails, but it builds SQL by gluing strings together.
    /// Two of its tests fail: an email that contains an apostrophe crashes it, and a crafted "email"
    /// returns someone else's account. Fix it without changing the method signature.
    /// </summary>
    public async Task<CustomerInfo?> FindCustomerByEmailAsync(string email)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        var sql = "SELECT CustomerId, FirstName, LastName, Email, Country, JoinedOn " +
                  "FROM dbo.Customers WHERE Email = '" + email + "'";

        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new CustomerInfo(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetString(3),
            reader.GetString(4),
            reader.GetFieldValue<DateOnly>(5));
    }

    /// <summary>
    /// A05: Place an order. All of it happens, or none of it does.
    /// <list type="number">
    ///   <item>Insert an Orders row for the customer: Status 'Pending', OrderDate = current UTC time.</item>
    ///   <item>For each line, insert an OrderItems row with the product's CURRENT price as UnitPrice,
    ///         and subtract the quantity from Products.StockQuantity.</item>
    ///   <item>If any product is missing or short on stock, roll everything back and throw
    ///         <see cref="InsufficientStockException"/> for that product.</item>
    ///   <item>Commit and return the new OrderId.</item>
    /// </list>
    /// Throw <see cref="ArgumentException"/> if <paramref name="lines"/> is empty, before touching the database.
    /// </summary>
    public Task<int> PlaceOrderAsync(int customerId, IReadOnlyList<OrderLine> lines)
    {
        throw new NotImplementedException("A05");
    }
}
