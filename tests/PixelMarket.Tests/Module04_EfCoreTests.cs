using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PixelMarket.Exercises.Models;
using PixelMarket.Exercises.Module04_EfCore;
using PixelMarket.Tests.Infrastructure;

namespace PixelMarket.Tests;

/// <summary>
/// Tests for src/PixelMarket.Exercises/Module04_EfCore. Some tests also count the SQL commands EF Core sends,
/// using an interceptor. The seed data is restored after every test.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class Module04_EfCoreTests(DatabaseFixture db) : IAsyncLifetime
{
    private readonly CommandCounter _sql = new();

    private EfCoreExercises CreateExercises()
    {
        var options = new DbContextOptionsBuilder<PixelMarketContext>()
            .UseSqlServer(db.ConnectionString)
            .AddInterceptors(_sql)
            .Options;
        return new EfCoreExercises(new PixelMarketContext(options));
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => db.ReseedAsync();

    [Fact]
    public async Task E01_GetActiveProductsInGenre_ReturnsActiveProductsOrderedByName()
    {
        Assert.Equal(
            [
                new ProductSummary(14, "Dominion of Dust", "Strategy", 44.99m),
                new ProductSummary(16, "Harbor Lords", "Strategy", 29.99m),
                new ProductSummary(15, "Pocket Legions", "Strategy", 12.99m),
                new ProductSummary(21, "Rust & Rivet", "Strategy", 22.99m),
            ],
            await CreateExercises().GetActiveProductsInGenreAsync("Strategy"));
    }

    [Fact]
    public async Task E01_GetActiveProductsInGenre_LeavesOutDiscontinuedProducts()
    {
        var names = (await CreateExercises().GetActiveProductsInGenreAsync("Puzzle")).Select(p => p.Name);

        Assert.Equal(["Gearbox Garden", "Prism Paths", "The Quiet Lattice"], names);
    }

    [Fact]
    public async Task E02_GetRevenueByGenre_SumsShippedOrdersPerGenre()
    {
        Assert.Equal(
            [
                new GenreRevenue("Action", 624.83m),
                new GenreRevenue("RPG", 564.87m),
                new GenreRevenue("Simulation", 329.85m),
                new GenreRevenue("Strategy", 310.87m),
                new GenreRevenue("Puzzle", 190.85m),
            ],
            await CreateExercises().GetRevenueByGenreAsync());
    }

    [Fact]
    public async Task E02_GetRevenueByGenre_GroupsInSql()
    {
        await CreateExercises().GetRevenueByGenreAsync();

        Assert.True(
            _sql.Count == 1 && _sql.Commands[0].Contains("GROUP BY", StringComparison.OrdinalIgnoreCase),
            "Expected one SQL query that does the GROUP BY on the server. " + _sql.Describe());
    }

    [Fact]
    public async Task E03_GetOrderSummaries_ReturnsTheRightNumbers()
    {
        var summaries = await CreateExercises().GetOrderSummariesAsync();

        Assert.Equal(42, summaries.Count);
        Assert.Equal(new OrderSummary(1, "Ava Martinez", 3, 45.97m), summaries[0]);
        Assert.Equal(new OrderSummary(8, "Liam O'Connor", 3, 38.97m), summaries[7]);
        Assert.Equal(new OrderSummary(22, "Olivia Dubois", 2, 74.98m), summaries[21]);
        Assert.Equal(new OrderSummary(42, "Chloe Nguyen", 2, 69.98m), summaries[41]);
        Assert.Equal(2372.18m, summaries.Sum(s => s.Total));
        Assert.Equal(82, summaries.Sum(s => s.Units));
    }

    [Fact]
    public async Task E03_GetOrderSummaries_UsesExactlyOneQuery()
    {
        await CreateExercises().GetOrderSummariesAsync();

        Assert.True(_sql.Count == 1, "Expected exactly 1 SQL query (no N+1). " + _sql.Describe());
    }

    [Fact]
    public async Task E04_GetTopRatedProducts_AveragesRatingsCorrectly()
    {
        var ratings = await CreateExercises().GetTopRatedProductsAsync(minReviews: 3);

        Assert.Equal(
            ["Starforge Chronicles", "Neon Drifters", "Hollow Lanterns", "Pocket Legions", "Iron Vanguard"],
            ratings.Select(r => r.ProductName));
        Assert.Equal([3, 4, 3, 3, 3], ratings.Select(r => r.ReviewCount));
        double[] expectedAverages = [4.67, 4.5, 4.33, 3.33, 3.0];
        for (var i = 0; i < expectedAverages.Length; i++)
        {
            Assert.Equal(expectedAverages[i], ratings[i].AverageRating, precision: 2);
        }
    }

    [Fact]
    public async Task E04_GetTopRatedProducts_RespectsMinReviews()
    {
        var ratings = await CreateExercises().GetTopRatedProductsAsync(minReviews: 4);

        Assert.Equal(["Neon Drifters"], ratings.Select(r => r.ProductName));
    }

    [Fact]
    public async Task E05_AddReview_SavesTheReviewAndReturnsItsId()
    {
        var reviewId = await CreateExercises().AddReviewAsync(productId: 5, customerId: 1, rating: 4, "Great sky battles.");

        Assert.True(reviewId > 32, $"Expected a new ReviewId above 32, got {reviewId}.");
        await using var connection = new SqlConnection(db.ConnectionString);
        var review = await connection.QuerySingleAsync<(int ProductId, int CustomerId, byte Rating, string Comment, DateTime CreatedOn)>(
            "SELECT ProductId, CustomerId, Rating, Comment, CreatedOn FROM dbo.Reviews WHERE ReviewId = @reviewId",
            new { reviewId });
        Assert.Equal((5, 1, (byte)4, "Great sky battles."), (review.ProductId, review.CustomerId, review.Rating, review.Comment));
        Assert.InRange(review.CreatedOn, DateTime.UtcNow.AddMinutes(-10), DateTime.UtcNow.AddMinutes(10));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public async Task E05_AddReview_RatingOutOfRange_ThrowsWithoutTouchingTheDatabase(int rating)
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => CreateExercises().AddReviewAsync(productId: 5, customerId: 1, rating, comment: null));

        Assert.True(_sql.Count == 0, "Validate the rating before using the database. " + _sql.Describe());
    }

    [Fact]
    public async Task E05_AddReview_SecondReviewOfTheSameProduct_ThrowsInvalidOperation()
    {
        // Customer 1 already reviewed product 1 in the seed data.
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateExercises().AddReviewAsync(productId: 1, customerId: 1, rating: 3, comment: null));
    }

    [Fact]
    public async Task E06_DiscontinueUnsoldProducts_UpdatesOnlyUnsoldProductsInOneStatement()
    {
        var changed = await CreateExercises().DiscontinueUnsoldProductsAsync();

        Assert.Equal(1, changed);
        Assert.True(_sql.Count == 1, "Expected one UPDATE statement and no SELECT first. " + _sql.Describe());

        await using var connection = new SqlConnection(db.ConnectionString);
        var discontinued = await connection.QueryAsync<int>(
            "SELECT ProductId FROM dbo.Products WHERE IsDiscontinued = 1 ORDER BY ProductId");
        Assert.Equal([4, 9, 21], discontinued);
    }
}
