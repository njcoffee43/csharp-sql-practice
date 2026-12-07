using Microsoft.EntityFrameworkCore;

namespace PixelMarket.Exercises.Module04_EfCore;

/// <summary>
/// The EF Core model of the existing PixelMarket database. The tables already exist, so there are no migrations:
/// this class only has to describe them correctly.
/// </summary>
public class PixelMarketContext(DbContextOptions<PixelMarketContext> options) : DbContext(options)
{
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    // E04: add the Reviews table to the model here.

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Most of the mapping comes from conventions: table name = DbSet name, key = "<Class>Id".
        // These are the things conventions can't work out on their own.
        modelBuilder.Entity<Product>().Property(p => p.Price).HasPrecision(10, 2);
        modelBuilder.Entity<OrderItem>().Property(i => i.UnitPrice).HasPrecision(10, 2);

        modelBuilder.Entity<Order>()
            .HasMany(o => o.Items)
            .WithOne(i => i.Order)
            .HasForeignKey(i => i.OrderId);
    }
}
