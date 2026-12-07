namespace PixelMarket.Exercises.Models;

// Shared result types the exercises return and the tests check.
// Positional records compare by value, so the tests can use Assert.Equal on them directly.

/// <summary>A product with its genre's name (not its id).</summary>
public sealed record ProductSummary(int ProductId, string Name, string Genre, decimal Price);

public sealed record GenreInfo(int GenreId, string Name);

public sealed record CustomerInfo(
    int CustomerId, string FirstName, string LastName, string Email, string Country, DateOnly JoinedOn);

/// <summary>Input for creating a customer. The database assigns the id; JoinedOn is today (UTC).</summary>
public sealed record NewCustomer(string FirstName, string LastName, string Email, string Country);

/// <summary>One line of a new order: which product and how many.</summary>
public sealed record OrderLine(int ProductId, int Quantity);

public sealed record PriceChange(int ProductId, decimal NewPrice);

/// <summary>An order with its customer's full name ("First Last") and its items.</summary>
public sealed record OrderDetails(
    int OrderId, string CustomerName, DateTime OrderDate, string Status, IReadOnlyList<OrderDetailsItem> Items);

public sealed record OrderDetailsItem(string ProductName, int Quantity, decimal UnitPrice);

/// <summary>Units = total quantity across the order's items. Total = sum of Quantity * UnitPrice.</summary>
public sealed record OrderSummary(int OrderId, string CustomerName, int Units, decimal Total);

public sealed record GenreRevenue(string Genre, decimal Revenue);

public sealed record ProductRating(string ProductName, int ReviewCount, double AverageRating);
