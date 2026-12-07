using PixelMarket.Exercises.Module06_Testing;
using PixelMarket.TestGrader;

namespace PixelMarket.MyTests;

/// <summary>
/// Module 06, part A: unit tests for CartPricer. The rules to cover are in
/// src/PixelMarket.Exercises/Module06_Testing/README.md.
///
/// Always get the pricer from Subjects.CartPricer(), never "new CartPricer()". The grader uses it to swap in
/// broken copies, and your tests should fail against those.
/// </summary>
public class CartPricerTests
{
    private readonly CartPricer _pricer = Subjects.CartPricer();

    // An example to start from: one behavior per test, in Arrange / Act / Assert order.
    [Fact]
    public void EmptyCart_CostsNothing()
    {
        // Arrange
        CartLine[] lines = [];

        // Act
        var total = _pricer.Price(lines);

        // Assert
        Assert.Equal(new CartTotal(Subtotal: 0m, Discount: 0m, Shipping: 0m, Total: 0m), total);
    }

    // Your tests go here. Try a [Theory] with [InlineData] for the boundary cases.
}
