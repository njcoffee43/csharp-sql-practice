namespace PixelMarket.Exercises.Module06_Testing;

/// <summary>One line in a shopping cart.</summary>
public sealed record CartLine(int ProductId, decimal UnitPrice, int Quantity);

/// <summary>The price breakdown of a cart. Total = Subtotal - Discount + Shipping.</summary>
public sealed record CartTotal(decimal Subtotal, decimal Discount, decimal Shipping, decimal Total);

/// <summary>
/// Module 06, part A: prices a shopping cart. This code is correct: your job is to write tests that prove it.
/// The rules are listed in Module06_Testing/README.md.
/// </summary>
/// <remarks>
/// The methods are virtual so the grader can make deliberately broken copies ("mutants") of this class.
/// Your tests should get their CartPricer from <c>Subjects.CartPricer()</c>, never with <c>new</c>.
/// </remarks>
public class CartPricer
{
    public const int MaxQuantity = 99;
    public const decimal BundleDiscountRate = 0.10m;
    public const int BundleMinimumProducts = 3;
    public const string CouponCode = "SAVE5";
    public const decimal CouponAmount = 5.00m;
    public const decimal CouponMinimum = 25.00m;
    public const decimal ShippingFee = 4.99m;
    public const decimal FreeShippingMinimum = 50.00m;

    public CartTotal Price(IReadOnlyList<CartLine> lines, string? couponCode = null)
    {
        ArgumentNullException.ThrowIfNull(lines);
        foreach (var line in lines)
        {
            ValidateLine(line);
        }

        if (lines.Count == 0)
        {
            return EmptyCart();
        }

        var subtotal = lines.Sum(line => line.UnitPrice * line.Quantity);
        var bundleDiscount = BundleDiscount(lines, subtotal);
        var couponDiscount = CouponDiscount(couponCode, subtotal, subtotal - bundleDiscount);
        var discount = bundleDiscount + couponDiscount;
        var shipping = Shipping(subtotal - discount);

        return new CartTotal(subtotal, discount, shipping, subtotal - discount + shipping);
    }

    protected virtual void ValidateLine(CartLine line)
    {
        if (line.Quantity < 1 || line.Quantity > MaxQuantity)
        {
            throw new ArgumentOutOfRangeException(nameof(line), line.Quantity, $"Quantity must be 1 to {MaxQuantity}.");
        }

        if (line.UnitPrice < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(line), line.UnitPrice, "Unit price can't be negative.");
        }
    }

    protected virtual CartTotal EmptyCart() => new(0m, 0m, 0m, 0m);

    protected virtual decimal BundleDiscount(IReadOnlyList<CartLine> lines, decimal subtotal) =>
        lines.Select(line => line.ProductId).Distinct().Count() >= BundleMinimumProducts
            ? RoundMoney(subtotal * BundleDiscountRate)
            : 0m;

    /// <param name="subtotal">The cart's subtotal before any discount.</param>
    /// <param name="afterBundleDiscount">The subtotal after the bundle discount.</param>
    protected virtual decimal CouponDiscount(string? code, decimal subtotal, decimal afterBundleDiscount)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return 0m;
        }

        if (!string.Equals(code.Trim(), CouponCode, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException($"Unknown coupon code '{code}'.", nameof(code));
        }

        return afterBundleDiscount >= CouponMinimum ? CouponAmount : 0m;
    }

    protected virtual decimal Shipping(decimal afterDiscounts) =>
        afterDiscounts >= FreeShippingMinimum ? 0m : ShippingFee;

    protected virtual decimal RoundMoney(decimal amount) =>
        Math.Round(amount, 2, MidpointRounding.AwayFromZero);
}
