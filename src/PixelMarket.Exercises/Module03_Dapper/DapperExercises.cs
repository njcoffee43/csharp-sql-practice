using Dapper;
using Microsoft.Data.SqlClient;
using PixelMarket.Exercises.Models;

namespace PixelMarket.Exercises.Module03_Dapper;

/// <summary>
/// Module 03: Dapper. Same database, much less boilerplate. You still write the SQL; Dapper maps the rows.
/// Tasks and hints: Module03_Dapper/README.md. Run the tests: dotnet test --filter Module03
/// </summary>
public sealed class DapperExercises(string connectionString)
{
    // Dapper adds its methods (QueryAsync, ExecuteAsync, ...) to the connection, and opens it for you
    // if it's closed. Use "await using var connection = CreateConnection();" in each method.
    private SqlConnection CreateConnection() => new(connectionString);

    /// <summary>
    /// D01: Return all genres ordered by Name.
    /// </summary>
    public Task<IReadOnlyList<GenreInfo>> GetGenresAsync()
    {
        throw new NotImplementedException("D01");
    }

    /// <summary>
    /// D02: Return one product with its genre's name, or null if there is no product with that id.
    /// </summary>
    public Task<ProductSummary?> GetProductAsync(int productId)
    {
        throw new NotImplementedException("D02");
    }

    /// <summary>
    /// D03: Return the products whose ids are in <paramref name="productIds"/>, ordered by ProductId.
    /// Ids that don't exist are ignored. Use one query, no matter how many ids there are.
    /// </summary>
    public Task<IReadOnlyList<ProductSummary>> GetProductsByIdsAsync(IReadOnlyCollection<int> productIds)
    {
        throw new NotImplementedException("D03");
    }

    /// <summary>
    /// D04: Return an order with its customer's full name ("First Last") and its items ordered by
    /// ProductName, or null if the order doesn't exist.
    /// </summary>
    public Task<OrderDetails?> GetOrderDetailsAsync(int orderId)
    {
        throw new NotImplementedException("D04");
    }

    /// <summary>
    /// D05: Apply every price change inside one transaction and return how many products were updated.
    /// If any ProductId doesn't exist, roll back (change nothing) and throw <see cref="KeyNotFoundException"/>.
    /// </summary>
    public Task<int> UpdatePricesAsync(IReadOnlyCollection<PriceChange> changes)
    {
        throw new NotImplementedException("D05");
    }
}
