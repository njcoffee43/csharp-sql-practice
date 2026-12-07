using Dapper;
using Microsoft.Data.SqlClient;
using PixelMarket.Tests.Infrastructure;

namespace PixelMarket.Tests;

/// <summary>
/// Checks your machine is set up. These pass before you've done any exercise.
/// If they fail, fix that first: every other test needs the database.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class SetupTests(DatabaseFixture db)
{
    [Theory]
    [InlineData("Genres", 6)]
    [InlineData("Products", 21)]
    [InlineData("Customers", 15)]
    [InlineData("Orders", 42)]
    [InlineData("OrderItems", 68)]
    [InlineData("Reviews", 32)]
    [InlineData("Employees", 11)]
    [InlineData("ProductViews", 200_000)]
    public async Task Database_HasTheSeedData(string table, int expectedRows)
    {
        await using var connection = new SqlConnection(db.ConnectionString);
        var rows = await connection.ExecuteScalarAsync<int>($"SELECT COUNT(*) FROM dbo.[{table}]");

        Assert.Equal(expectedRows, rows);
    }
}
