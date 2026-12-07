using Dapper;
using Microsoft.Data.SqlClient;
using PixelMarket.Exercises.Models;
using PixelMarket.Exercises.Module03_Dapper;
using PixelMarket.Tests.Infrastructure;

namespace PixelMarket.Tests;

/// <summary>Tests for src/PixelMarket.Exercises/Module03_Dapper. The seed data is restored after every test.</summary>
[Collection(DatabaseCollection.Name)]
public sealed class Module03_DapperTests(DatabaseFixture db) : IAsyncLifetime
{
    private DapperExercises Exercises => new(db.ConnectionString);

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => db.ReseedAsync();

    [Fact]
    public async Task D01_GetGenres_ReturnsAllGenresOrderedByName()
    {
        Assert.Equal(
            [
                new GenreInfo(1, "Action"),
                new GenreInfo(6, "Horror"),
                new GenreInfo(2, "Puzzle"),
                new GenreInfo(3, "RPG"),
                new GenreInfo(5, "Simulation"),
                new GenreInfo(4, "Strategy"),
            ],
            await Exercises.GetGenresAsync());
    }

    [Fact]
    public async Task D02_GetProduct_ReturnsTheProductWithItsGenreName()
    {
        Assert.Equal(
            new ProductSummary(13, "Starforge Chronicles", "RPG", 69.99m),
            await Exercises.GetProductAsync(13));
    }

    [Fact]
    public async Task D02_GetProduct_UnknownId_ReturnsNull()
    {
        Assert.Null(await Exercises.GetProductAsync(999));
    }

    [Fact]
    public async Task D03_GetProductsByIds_ReturnsTheMatchesOrderedById()
    {
        Assert.Equal(
            [
                new ProductSummary(1, "Neon Drifters", "Action", 29.99m),
                new ProductSummary(3, "Shadow Courier", "Action", 19.99m),
                new ProductSummary(10, "Ember Crown", "RPG", 49.99m),
            ],
            await Exercises.GetProductsByIdsAsync([10, 3, 999, 1]));
    }

    [Fact]
    public async Task D03_GetProductsByIds_EmptyList_ReturnsEmptyList()
    {
        Assert.Empty(await Exercises.GetProductsByIdsAsync([]));
    }

    [Fact]
    public async Task D04_GetOrderDetails_ReturnsTheOrderWithItsItems()
    {
        var order = await Exercises.GetOrderDetailsAsync(22);

        Assert.NotNull(order);
        Assert.Equal(22, order.OrderId);
        Assert.Equal("Olivia Dubois", order.CustomerName);
        Assert.Equal(new DateTime(2025, 1, 9, 8, 30, 0), order.OrderDate);
        Assert.Equal("Shipped", order.Status);
        Assert.Equal(
            [
                new OrderDetailsItem("Ember Crown", 1, 44.99m),
                new OrderDetailsItem("Hollow Lanterns", 1, 29.99m),
            ],
            order.Items);
    }

    [Fact]
    public async Task D04_GetOrderDetails_UnknownOrder_ReturnsNull()
    {
        Assert.Null(await Exercises.GetOrderDetailsAsync(999));
    }

    [Fact]
    public async Task D05_UpdatePrices_UpdatesEveryProductAndReturnsTheCount()
    {
        var updated = await Exercises.UpdatePricesAsync([new PriceChange(1, 24.99m), new PriceChange(2, 49.99m)]);

        Assert.Equal(2, updated);
        Assert.Equal(24.99m, await PriceOf(1));
        Assert.Equal(49.99m, await PriceOf(2));
    }

    [Fact]
    public async Task D05_UpdatePrices_UnknownProduct_ChangesNothingAndThrows()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => Exercises.UpdatePricesAsync([new PriceChange(1, 1.00m), new PriceChange(999, 5.00m)]));

        Assert.Equal(29.99m, await PriceOf(1));
    }

    private async Task<decimal> PriceOf(int productId)
    {
        await using var connection = new SqlConnection(db.ConnectionString);
        return await connection.ExecuteScalarAsync<decimal>(
            "SELECT Price FROM dbo.Products WHERE ProductId = @productId", new { productId });
    }
}
