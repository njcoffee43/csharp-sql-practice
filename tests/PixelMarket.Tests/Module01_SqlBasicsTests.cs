using PixelMarket.Tests.Infrastructure;
using static PixelMarket.Tests.Infrastructure.ResultTable;

namespace PixelMarket.Tests;

/// <summary>Runs each .sql file in src/PixelMarket.Exercises/Module01_SqlBasics and checks its rows.</summary>
[Collection(DatabaseCollection.Name)]
public sealed class Module01_SqlBasicsTests(DatabaseFixture db)
{
    private Task<ResultTable> Run(string fileName) =>
        SqlExercise.RunAsync(db.ConnectionString, "Module01_SqlBasics", fileName);

    [Fact]
    public async Task Q01_CheapActiveProducts()
    {
        var result = await Run("Q01_cheap_active_products.sql");
        result.ShouldMatch(
            ["Name", "Price"],
            Row("Prism Paths", 7.99m),
            Row("Pocket Legions", 12.99m),
            Row("Cozy Corner Cafe", 14.99m),
            Row("Gearbox Garden", 14.99m),
            Row("Orchard Valley", 19.99m),
            Row("Shadow Courier", 19.99m),
            Row("The Quiet Lattice", 19.99m));
    }

    [Fact]
    public async Task Q02_ProductsReleasedIn2024()
    {
        var result = await Run("Q02_products_released_2024.sql");
        result.ShouldMatch(
            ["ProductName", "GenreName", "ReleaseDate"],
            Row("Transit Tycoon", "Simulation", new DateOnly(2024, 2, 29)),
            Row("The Quiet Lattice", "Puzzle", new DateOnly(2024, 4, 22)),
            Row("Pocket Legions", "Strategy", new DateOnly(2024, 6, 5)),
            Row("Cozy Corner Cafe", "Simulation", new DateOnly(2024, 8, 8)),
            Row("Iron Vanguard", "Action", new DateOnly(2024, 9, 20)),
            Row("Ember Crown", "RPG", new DateOnly(2024, 11, 8)),
            Row("Harbor Lords", "Strategy", new DateOnly(2024, 12, 3)));
    }

    [Fact]
    public async Task Q03_CustomersWithoutOrders()
    {
        var result = await Run("Q03_customers_without_orders.sql");
        result.ShouldMatch(
            ["CustomerId", "FullName"],
            Row(13, "Grace Lee"),
            Row(14, "Oscar Berg"));
    }

    [Fact]
    public async Task Q04_CustomerSpend()
    {
        var result = await Run("Q04_customer_spend.sql");
        result.ShouldMatch(
            ["CustomerId", "ShippedOrders", "TotalSpent"],
            Row(1, 5, 253.90m),
            Row(10, 3, 209.93m),
            Row(9, 3, 199.95m),
            Row(8, 3, 184.94m),
            Row(7, 3, 184.93m),
            Row(2, 4, 167.90m),
            Row(3, 3, 164.94m),
            Row(4, 3, 159.93m),
            Row(11, 2, 137.97m),
            Row(5, 2, 129.96m),
            Row(12, 2, 128.95m),
            Row(6, 2, 97.97m));
    }

    [Fact]
    public async Task Q05_ProductsPerGenre()
    {
        var result = await Run("Q05_products_per_genre.sql");
        result.ShouldMatch(
            ["GenreName", "ProductCount"],
            Row("Action", 5),
            Row("Puzzle", 4),
            Row("RPG", 4),
            Row("Simulation", 4),
            Row("Strategy", 4),
            Row("Horror", 0));
    }

    [Fact]
    public async Task Q06_BestSellers()
    {
        var result = await Run("Q06_best_sellers.sql");
        result.ShouldMatch(
            ["ProductName", "UnitsSold"],
            Row("Pocket Legions", 7),
            Row("Prism Paths", 7),
            Row("Gearbox Garden", 5),
            Row("Neon Drifters", 5),
            Row("Orchard Valley", 5));
    }

    [Fact]
    public async Task Q07_AboveGenreAverage()
    {
        var result = await Run("Q07_above_genre_average.sql");
        result.ShouldMatch(
            ["ProductName", "GenreName", "Price"],
            Row("Iron Vanguard", "Action", 59.99m),
            Row("Sky Rampart", "Action", 39.99m),
            Row("The Quiet Lattice", "Puzzle", 19.99m),
            Row("Gearbox Garden", "Puzzle", 14.99m),
            Row("Starforge Chronicles", "RPG", 69.99m),
            Row("Ember Crown", "RPG", 49.99m),
            Row("Deep Sea Lab", "Simulation", 34.99m),
            Row("Transit Tycoon", "Simulation", 24.99m),
            Row("Dominion of Dust", "Strategy", 44.99m),
            Row("Harbor Lords", "Strategy", 29.99m));
    }

    [Fact]
    public async Task Q08_BigSpenders()
    {
        var result = await Run("Q08_big_spenders.sql");
        result.ShouldMatch(
            ["CustomerId", "FullName", "TotalSpent"],
            Row(1, "Ava Martinez", 253.90m),
            Row(10, "James Wilson", 209.93m),
            Row(9, "Chloe Nguyen", 199.95m),
            Row(8, "Lucas Silva", 184.94m),
            Row(7, "Olivia Dubois", 184.93m));
    }

    [Fact]
    public async Task Q09_TopTwoPerGenre()
    {
        var result = await Run("Q09_top_two_per_genre.sql");
        result.ShouldMatch(
            ["GenreName", "ProductName", "UnitsSold", "RankInGenre"],
            Row("Action", "Neon Drifters", 5, 1),
            Row("Action", "Iron Vanguard", 4, 2),
            Row("Puzzle", "Prism Paths", 7, 1),
            Row("Puzzle", "Gearbox Garden", 5, 2),
            Row("RPG", "Hollow Lanterns", 4, 1),
            Row("RPG", "Ember Crown", 3, 2),
            Row("Simulation", "Orchard Valley", 5, 1),
            Row("Simulation", "Cozy Corner Cafe", 4, 2),
            Row("Strategy", "Pocket Legions", 7, 1),
            Row("Strategy", "Dominion of Dust", 3, 2));
    }

    [Fact]
    public async Task Q10_MonthlyRunningTotal()
    {
        var result = await Run("Q10_monthly_running_total.sql");
        result.ShouldMatch(
            ["OrderMonth", "Revenue", "RunningTotal"],
            Row(1, 114.96m, 114.96m),
            Row(2, 59.98m, 174.94m),
            Row(3, 69.98m, 244.92m),
            Row(4, 159.97m, 404.89m),
            Row(5, 127.95m, 532.84m),
            Row(6, 74.98m, 607.82m),
            Row(7, 138.94m, 746.76m),
            Row(8, 159.96m, 906.72m),
            Row(9, 54.98m, 961.70m),
            Row(10, 149.96m, 1111.66m));
    }

    [Fact]
    public async Task Q11_OrgChart()
    {
        var result = await Run("Q11_org_chart.sql");
        result.ShouldMatch(
            ["FullName", "Title", "Level"],
            Row("Elena Petrova", "Support Lead", 1),
            Row("Tom Becker", "Warehouse Manager", 1),
            Row("Kai Moreno", "Picker", 2),
            Row("Ruth Ng", "Support Agent", 2),
            Row("Sam Ortiz", "Picker", 2));
    }

    [Fact]
    public async Task Q12_PriceBands()
    {
        var result = await Run("Q12_price_bands.sql");
        result.ShouldMatch(
            ["PriceBand", "ProductCount"],
            Row("Budget", 6),
            Row("Standard", 11),
            Row("Premium", 4));
    }

    [Fact]
    public async Task Q13_Pagination()
    {
        var result = await Run("Q13_pagination.sql");
        result.ShouldMatch(
            ["ProductId", "Name"],
            Row(15, "Pocket Legions"),
            Row(7, "Prism Paths"),
            Row(21, "Rust & Rivet"),
            Row(12, "Saltwind Saga"),
            Row(3, "Shadow Courier"));
    }

    [Fact]
    public async Task Q14_AverageRatings()
    {
        var result = await Run("Q14_average_ratings.sql");
        result.ShouldMatch(
            ["ProductName", "ReviewCount", "AvgRating"],
            Row("Starforge Chronicles", 3, 4.67m),
            Row("Neon Drifters", 4, 4.50m),
            Row("Hollow Lanterns", 3, 4.33m),
            Row("Pocket Legions", 3, 3.33m),
            Row("Iron Vanguard", 3, 3.00m));
    }
}
