using Dapper;
using Microsoft.Data.SqlClient;

namespace PixelMarket.Exercises.Module06_Testing;

/// <summary>A product whose stock is running low.</summary>
public sealed record LowStockItem(int ProductId, string Name, int StockQuantity);

/// <summary>
/// Module 06, part B: stock management against the real database. This code is correct: your job is to write
/// integration tests that prove it. The rules are listed in Module06_Testing/README.md.
/// </summary>
/// <remarks>
/// The members are virtual so the grader can make deliberately broken copies ("mutants") of this class.
/// Your tests should get their StockService from <c>Subjects.StockService(connectionString)</c>, never with <c>new</c>.
/// </remarks>
public class StockService(string connectionString)
{
    public const int MaxRestock = 1000;

    /// <summary>
    /// Products that are NOT discontinued and have <paramref name="threshold"/> or fewer in stock,
    /// ordered by StockQuantity (lowest first), then Name.
    /// </summary>
    public async Task<IReadOnlyList<LowStockItem>> GetLowStockAsync(int threshold)
    {
        if (threshold < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(threshold), threshold, "Threshold can't be negative.");
        }

        await using var connection = new SqlConnection(connectionString);
        return (await connection.QueryAsync<LowStockItem>(LowStockSql, new { threshold })).AsList();
    }

    /// <summary>
    /// Adds <paramref name="quantity"/> (1 to 1000) to a product's stock and returns the new stock level.
    /// Throws <see cref="KeyNotFoundException"/> if the product doesn't exist.
    /// </summary>
    public async Task<int> RestockAsync(int productId, int quantity)
    {
        ValidateRestockQuantity(quantity);

        await using var connection = new SqlConnection(connectionString);
        var newStock = await connection.QuerySingleOrDefaultAsync<int?>(RestockSql, new { productId, quantity });
        return newStock ?? OnMissingProduct(productId);
    }

    protected virtual string LowStockSql => """
        SELECT ProductId, Name, StockQuantity
        FROM dbo.Products
        WHERE IsDiscontinued = 0 AND StockQuantity <= @threshold
        ORDER BY StockQuantity, Name;
        """;

    protected virtual string RestockSql => """
        UPDATE dbo.Products
        SET StockQuantity = StockQuantity + @quantity
        OUTPUT INSERTED.StockQuantity
        WHERE ProductId = @productId;
        """;

    protected virtual void ValidateRestockQuantity(int quantity)
    {
        if (quantity < 1 || quantity > MaxRestock)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), quantity, $"Restock quantity must be 1 to {MaxRestock}.");
        }
    }

    protected virtual int OnMissingProduct(int productId) =>
        throw new KeyNotFoundException($"Product {productId} doesn't exist.");
}
