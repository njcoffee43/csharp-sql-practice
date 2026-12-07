namespace PixelMarket.Exercises.Module04_EfCore;

// EF Core entity classes for the PixelMarket tables. Reviews is missing: adding it is exercise E04.
// These are separate from the records in Models/: entities mirror tables, records are what the exercises return.

public class Genre
{
    public int GenreId { get; set; }
    public string Name { get; set; } = "";

    public List<Product> Products { get; set; } = [];
}

public class Product
{
    public int ProductId { get; set; }
    public string Name { get; set; } = "";
    public int GenreId { get; set; }
    public decimal Price { get; set; }
    public DateOnly ReleaseDate { get; set; }
    public int StockQuantity { get; set; }
    public bool IsDiscontinued { get; set; }

    public Genre Genre { get; set; } = null!;
    public List<OrderItem> OrderItems { get; set; } = [];
}

public class Customer
{
    public int CustomerId { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Country { get; set; } = "";
    public DateOnly JoinedOn { get; set; }

    public List<Order> Orders { get; set; } = [];
}

public class Order
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = "";

    public Customer Customer { get; set; } = null!;
    public List<OrderItem> Items { get; set; } = [];
}

public class OrderItem
{
    public int OrderItemId { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
