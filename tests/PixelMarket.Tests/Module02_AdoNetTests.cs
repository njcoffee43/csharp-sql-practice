using Dapper;
using Microsoft.Data.SqlClient;
using PixelMarket.Exercises.Models;
using PixelMarket.Exercises.Module02_AdoNet;
using PixelMarket.Tests.Infrastructure;

namespace PixelMarket.Tests;

/// <summary>
/// Tests for src/PixelMarket.Exercises/Module02_AdoNet. The tests check the database with Dapper,
/// so they don't depend on your code being right. The seed data is restored after every test.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class Module02_AdoNetTests(DatabaseFixture db) : IAsyncLifetime
{
    private AdoNetExercises Exercises => new(db.ConnectionString);

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => db.ReseedAsync();

    [Fact]
    public async Task A01_CountActiveProducts()
    {
        Assert.Equal(19, await Exercises.CountActiveProductsAsync());
    }

    [Fact]
    public async Task A02_GetProductsByGenre_ReturnsTheGenresProductsOrderedByName()
    {
        var products = await Exercises.GetProductsByGenreAsync("Puzzle");

        Assert.Equal(
            [
                new ProductSummary(6, "Gearbox Garden", "Puzzle", 14.99m),
                new ProductSummary(7, "Prism Paths", "Puzzle", 7.99m),
                new ProductSummary(8, "The Quiet Lattice", "Puzzle", 19.99m),
                new ProductSummary(9, "Tile Tactician", "Puzzle", 4.99m),
            ],
            products);
    }

    [Fact]
    public async Task A02_GetProductsByGenre_UnknownGenre_ReturnsEmptyList()
    {
        Assert.Empty(await Exercises.GetProductsByGenreAsync("Sports"));
    }

    [Fact]
    public async Task A03_AddCustomer_InsertsTheRowAndReturnsItsId()
    {
        var id = await Exercises.AddCustomerAsync(new NewCustomer("Iris", "Novak", "iris.novak@example.com", "Croatia"));

        Assert.True(id > 15, $"Expected a new CustomerId above 15, got {id}.");
        await using var connection = new SqlConnection(db.ConnectionString);
        var row = await connection.QuerySingleOrDefaultAsync<(string First, string Last, string Email, string Country, DateTime JoinedOn)>(
            "SELECT FirstName, LastName, Email, Country, JoinedOn FROM dbo.Customers WHERE CustomerId = @id", new { id });
        Assert.Equal(("Iris", "Novak", "iris.novak@example.com", "Croatia"), (row.First, row.Last, row.Email, row.Country));
        Assert.Equal(DateTime.UtcNow.Date, row.JoinedOn.Date);
    }

    [Fact]
    public async Task A03_AddCustomer_DuplicateEmail_ThrowsDuplicateEmailException()
    {
        var duplicate = new NewCustomer("Another", "Ava", "ava.martinez@example.com", "USA");

        var ex = await Assert.ThrowsAsync<DuplicateEmailException>(() => Exercises.AddCustomerAsync(duplicate));
        Assert.Equal("ava.martinez@example.com", ex.Email);
    }

    [Fact]
    public async Task A04_FindCustomerByEmail_FindsTheCustomer()
    {
        var customer = await Exercises.FindCustomerByEmailAsync("sofia.rossi@example.com");

        Assert.Equal(
            new CustomerInfo(3, "Sofia", "Rossi", "sofia.rossi@example.com", "Italy", new DateOnly(2022, 5, 20)),
            customer);
    }

    [Fact]
    public async Task A04_FindCustomerByEmail_UnknownEmail_ReturnsNull()
    {
        Assert.Null(await Exercises.FindCustomerByEmailAsync("nobody@example.com"));
    }

    [Fact]
    public async Task A04_FindCustomerByEmail_HandlesAnApostrophe()
    {
        var customer = await Exercises.FindCustomerByEmailAsync("liam.o'connor@example.com");

        Assert.Equal(2, customer?.CustomerId);
    }

    [Fact]
    public async Task A04_FindCustomerByEmail_CannotBeTrickedIntoReturningSomeoneElse()
    {
        var customer = await Exercises.FindCustomerByEmailAsync("nobody@example.com' OR '1'='1");

        Assert.Null(customer);
    }

    [Fact]
    public async Task A05_PlaceOrder_CreatesTheOrderAndItsItemsAndReducesStock()
    {
        var orderId = await Exercises.PlaceOrderAsync(13, [new OrderLine(13, 2), new OrderLine(7, 1)]);

        await using var connection = new SqlConnection(db.ConnectionString);
        var order = await connection.QuerySingleAsync<(int CustomerId, DateTime OrderDate, string Status)>(
            "SELECT CustomerId, OrderDate, Status FROM dbo.Orders WHERE OrderId = @orderId", new { orderId });
        Assert.Equal(13, order.CustomerId);
        Assert.Equal("Pending", order.Status);
        Assert.InRange(order.OrderDate, DateTime.UtcNow.AddMinutes(-10), DateTime.UtcNow.AddMinutes(10));

        var items = (await connection.QueryAsync<(int ProductId, int Quantity, decimal UnitPrice)>(
            "SELECT ProductId, Quantity, UnitPrice FROM dbo.OrderItems WHERE OrderId = @orderId ORDER BY ProductId",
            new { orderId })).ToList();
        Assert.Equal([(7, 1, 7.99m), (13, 2, 69.99m)], items);

        Assert.Equal(119, await StockOf(connection, 7));
        Assert.Equal(48, await StockOf(connection, 13));
    }

    [Fact]
    public async Task A05_PlaceOrder_NotEnoughStock_ChangesNothingAndThrows()
    {
        // Product 7 has 120 in stock, product 12 only has 15.
        var ex = await Assert.ThrowsAsync<InsufficientStockException>(
            () => Exercises.PlaceOrderAsync(13, [new OrderLine(7, 1), new OrderLine(12, 16)]));
        Assert.Equal(12, ex.ProductId);

        await using var connection = new SqlConnection(db.ConnectionString);
        Assert.Equal(42, await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM dbo.Orders"));
        Assert.Equal(68, await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM dbo.OrderItems"));
        Assert.Equal(120, await StockOf(connection, 7));
        Assert.Equal(15, await StockOf(connection, 12));
    }

    [Fact]
    public async Task A05_PlaceOrder_UnknownProduct_ThrowsInsufficientStock()
    {
        var ex = await Assert.ThrowsAsync<InsufficientStockException>(
            () => Exercises.PlaceOrderAsync(13, [new OrderLine(999, 1)]));
        Assert.Equal(999, ex.ProductId);

        await using var connection = new SqlConnection(db.ConnectionString);
        Assert.Equal(42, await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM dbo.Orders"));
    }

    [Fact]
    public async Task A05_PlaceOrder_NoLines_ThrowsArgumentException()
    {
        await Assert.ThrowsAnyAsync<ArgumentException>(() => Exercises.PlaceOrderAsync(13, []));
    }

    private static Task<int> StockOf(SqlConnection connection, int productId) =>
        connection.ExecuteScalarAsync<int>(
            "SELECT StockQuantity FROM dbo.Products WHERE ProductId = @productId", new { productId });
}
