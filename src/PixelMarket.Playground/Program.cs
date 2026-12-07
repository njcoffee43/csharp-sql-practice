using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PixelMarket.Database;
using PixelMarket.Exercises.Models;
using PixelMarket.Exercises.Module02_AdoNet;
using PixelMarket.Exercises.Module03_Dapper;
using PixelMarket.Exercises.Module04_EfCore;

// ─────────────────────────────────────────────────────────────────────────────────────────────
// Playground: run your own C# against the PixelMarket database, then look at the result in SSMS.
//
//   Run it:   dotnet run --project src/PixelMarket.Playground     (or the "Run playground" task)
//   Undo:     dotnet run --project src/PixelMarket.Database -- reseed
//
// The tests use a different database (PixelMarket_Tests) and reset it after every test, so you
// never see their changes. This program changes the database you look at in SSMS.
// Nothing here is graded. Edit it however you like.
// ─────────────────────────────────────────────────────────────────────────────────────────────

var connectionString = DatabaseInstaller.ConnectionString(DatabaseInstaller.PlaygroundDatabase);
Console.WriteLine($"Playground database: {connectionString}");
Console.WriteLine();

// The three ways of talking to the database you practice in Modules 02 to 04, all pointed at PixelMarket.
var ado = new AdoNetExercises(connectionString);
var dapper = new DapperExercises(connectionString);

// EF Core prints every SQL command it sends here, so you can see what your LINQ turned into.
var efOptions = new DbContextOptionsBuilder<PixelMarketContext>()
    .UseSqlServer(connectionString)
    .LogTo(Console.WriteLine, [DbLoggerCategory.Database.Command.Name], LogLevel.Information)
    .Options;
await using var db = new PixelMarketContext(efOptions);
var ef = new EfCoreExercises(db);

// ── Try things below ─────────────────────────────────────────────────────────────────────────
// Uncomment a line once you've finished that exercise, run the playground, then check SSMS.

// A01:  Console.WriteLine($"Active products: {await ado.CountActiveProductsAsync()}");

// A03:  var id = await ado.AddCustomerAsync(new NewCustomer("Test", "Player", $"player{Random.Shared.Next(100000)}@example.com", "USA"));
//       Console.WriteLine($"Added customer {id}. In SSMS: SELECT * FROM dbo.Customers WHERE CustomerId = {id};");

// A05:  var orderId = await ado.PlaceOrderAsync(13, [new OrderLine(7, 1)]);
//       Console.WriteLine($"Placed order {orderId}. Check dbo.Orders, dbo.OrderItems and Products.StockQuantity for product 7.");

// D05:  await dapper.UpdatePricesAsync([new PriceChange(1, 24.99m)]);

// E03:  foreach (var summary in await ef.GetOrderSummariesAsync()) Console.WriteLine(summary);

// E06:  Console.WriteLine($"Discontinued {await ef.DiscontinueUnsoldProductsAsync()} product(s).");

Console.WriteLine("Nothing to run yet: uncomment an example in src/PixelMarket.Playground/Program.cs, or write your own.");
