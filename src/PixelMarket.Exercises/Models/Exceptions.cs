namespace PixelMarket.Exercises.Models;

/// <summary>Thrown when a new customer's email is already taken.</summary>
public sealed class DuplicateEmailException(string email, Exception? innerException = null)
    : Exception($"A customer with the email '{email}' already exists.", innerException)
{
    public string Email { get; } = email;
}

/// <summary>Thrown when an order asks for more of a product than is in stock (or the product doesn't exist).</summary>
public sealed class InsufficientStockException(int productId)
    : Exception($"Not enough stock for product {productId}.")
{
    public int ProductId { get; } = productId;
}
