using Microsoft.EntityFrameworkCore;
using PixelMarket.Exercises.Models;

namespace PixelMarket.Exercises.Module04_EfCore;

/// <summary>
/// Module 04: EF Core. LINQ instead of SQL strings, but you still need to know what SQL it turns into.
/// Tasks and hints: Module04_EfCore/README.md. Run the tests: dotnet test --filter Module04
/// </summary>
public sealed class EfCoreExercises(PixelMarketContext db)
{
    /// <summary>
    /// E01: Return the products in this genre that are NOT discontinued, ordered by Name.
    /// </summary>
    public Task<IReadOnlyList<ProductSummary>> GetActiveProductsInGenreAsync(string genreName)
    {
        throw new NotImplementedException("E01");
    }

    /// <summary>
    /// E02: Return the revenue (sum of Quantity * UnitPrice) of Shipped orders per genre, highest first.
    /// Leave out genres with no revenue. The grouping must run in SQL, not in memory.
    /// </summary>
    public Task<IReadOnlyList<GenreRevenue>> GetRevenueByGenreAsync()
    {
        throw new NotImplementedException("E02");
    }

    /// <summary>
    /// E03: This one already returns the right answer, slowly: 1 query for the orders, then 1 more per order.
    /// That's the "N+1 queries" problem. Make it return the same results with exactly ONE SQL query.
    /// </summary>
    public async Task<IReadOnlyList<OrderSummary>> GetOrderSummariesAsync()
    {
        var orders = await db.Orders
            .Include(o => o.Customer)
            .OrderBy(o => o.OrderId)
            .ToListAsync();

        var summaries = new List<OrderSummary>();
        foreach (var order in orders)
        {
            var items = await db.OrderItems
                .Where(i => i.OrderId == order.OrderId)
                .ToListAsync();

            summaries.Add(new OrderSummary(
                order.OrderId,
                order.Customer.FirstName + " " + order.Customer.LastName,
                items.Sum(i => i.Quantity),
                items.Sum(i => i.Quantity * i.UnitPrice)));
        }

        return summaries;
    }

    /// <summary>
    /// E04: Return products with at least <paramref name="minReviews"/> reviews, with their review count and
    /// average rating, ordered by AverageRating (highest first), then ProductName.
    /// The model doesn't know about the Reviews table yet: add a Review entity to it first.
    /// </summary>
    public Task<IReadOnlyList<ProductRating>> GetTopRatedProductsAsync(int minReviews)
    {
        throw new NotImplementedException("E04");
    }

    /// <summary>
    /// E05: Add a review (CreatedOn = current UTC time) and return its new ReviewId.
    /// Throw <see cref="ArgumentOutOfRangeException"/> if rating isn't 1 to 5, without touching the database.
    /// Throw <see cref="InvalidOperationException"/> if this customer already reviewed this product.
    /// </summary>
    public Task<int> AddReviewAsync(int productId, int customerId, int rating, string? comment)
    {
        throw new NotImplementedException("E05");
    }

    /// <summary>
    /// E06: Mark as discontinued every product that isn't discontinued yet and has never been part of a
    /// Shipped order. Return how many products changed. Use ONE SQL statement: don't load the products.
    /// </summary>
    public Task<int> DiscontinueUnsoldProductsAsync()
    {
        throw new NotImplementedException("E06");
    }
}
