using PixelMarket.Exercises.Module06_Testing;

namespace PixelMarket.TestGrader;

// ─────────────────────────────────────────────────────────────────────────────────────────────
// SPOILERS: every bug the grader plants is listed here. Write your tests from the rules in the
// Module 06 README first, run the grader, and only come here to understand a mutant you missed.
// ─────────────────────────────────────────────────────────────────────────────────────────────

/// <summary>One deliberately broken copy of a class under test.</summary>
public sealed record Mutant(
    string Id,
    string Bug,
    string Hint,
    Func<CartPricer>? CreateCartPricer = null,
    Func<string, StockService>? CreateStockService = null)
{
    public bool IsCart => CreateCartPricer is not null;
}

public static class MutantCatalog
{
    public static IReadOnlyList<Mutant> All { get; } =
    [
        new("C1", "Accepts a quantity of 100.",
            "Test the edges of the allowed range: 1 and 99 are fine; 0 and 100 must throw.",
            CreateCartPricer: () => new QuantityLimitTooHigh()),
        new("C2", "Accepts a negative unit price.",
            "Bad input isn't only about quantity. What else on a CartLine can be invalid?",
            CreateCartPricer: () => new NegativePriceAllowed()),
        new("C3", "Gives the bundle discount with only 2 different products.",
            "Test just below the bundle threshold as well as at it.",
            CreateCartPricer: () => new BundleAtTwoProducts()),
        new("C4", "Counts cart lines instead of different products for the bundle discount.",
            "What if the same product appears on two lines?",
            CreateCartPricer: () => new BundleCountsLines()),
        new("C5", "Rounds the bundle discount with banker's rounding (to even) instead of away from zero.",
            "Find a subtotal whose 10% ends in exactly half a cent, like 10.25.",
            CreateCartPricer: () => new BankersRounding()),
        new("C6", "The coupon code is case-sensitive.",
            "The rules say the code works in any letter case. Test a lowercase version.",
            CreateCartPricer: () => new CouponCaseSensitive()),
        new("C7", "Checks the coupon minimum before the bundle discount instead of after it.",
            "Build a cart that's over 25.00 before the bundle discount but under 25.00 after it.",
            CreateCartPricer: () => new CouponCheckedBeforeBundle()),
        new("C8", "Silently ignores an unknown coupon code.",
            "What should happen with a code that doesn't exist?",
            CreateCartPricer: () => new UnknownCouponIgnored()),
        new("C9", "Free shipping only above 50.00, not at exactly 50.00.",
            "Boundaries again: test a cart that comes to exactly 50.00 after discounts.",
            CreateCartPricer: () => new FreeShippingAboveOnly()),
        new("C10", "Charges shipping on an empty cart.",
            "What does an empty cart cost?",
            CreateCartPricer: () => new EmptyCartChargesShipping()),

        new("S1", "Low stock leaves out products with exactly the threshold in stock.",
            "\"Threshold or fewer\": use a threshold equal to some product's stock level.",
            CreateStockService: cs => new LowStockExclusive(cs)),
        new("S2", "Low stock includes discontinued products.",
            "The seed data has discontinued products with 0 in stock. Should they be listed?",
            CreateStockService: cs => new LowStockIncludesDiscontinued(cs)),
        new("S3", "Low stock is ordered by Name instead of StockQuantity.",
            "Check the order, with a threshold where name order and stock order differ.",
            CreateStockService: cs => new LowStockOrderedByName(cs)),
        new("S4", "Restock accepts a quantity of 0.",
            "Test the lower edge of the restock quantity range.",
            CreateStockService: cs => new RestockAllowsZero(cs)),
        new("S5", "Restock accepts a quantity of 1001.",
            "Test the upper edge of the restock quantity range.",
            CreateStockService: cs => new RestockAllowsTooMany(cs)),
        new("S6", "Restock replaces the stock level instead of adding to it.",
            "Restock a product that already has stock and check the exact new level, in the database too.",
            CreateStockService: cs => new RestockOverwrites(cs)),
        new("S7", "Restocking a product that doesn't exist returns 0 instead of throwing.",
            "What should happen for a ProductId that isn't in the table?",
            CreateStockService: cs => new MissingProductReturnsZero(cs)),
    ];

    public static Mutant? Find(string id) =>
        All.FirstOrDefault(m => string.Equals(m.Id, id, StringComparison.OrdinalIgnoreCase));

    // ── CartPricer mutants ──────────────────────────────────────────────────────────────────

    private sealed class QuantityLimitTooHigh : CartPricer
    {
        protected override void ValidateLine(CartLine line)
        {
            if (line.Quantity < 1 || line.Quantity > MaxQuantity + 1)
            {
                throw new ArgumentOutOfRangeException(nameof(line));
            }

            if (line.UnitPrice < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(line));
            }
        }
    }

    private sealed class NegativePriceAllowed : CartPricer
    {
        protected override void ValidateLine(CartLine line)
        {
            if (line.Quantity < 1 || line.Quantity > MaxQuantity)
            {
                throw new ArgumentOutOfRangeException(nameof(line));
            }
        }
    }

    private sealed class BundleAtTwoProducts : CartPricer
    {
        protected override decimal BundleDiscount(IReadOnlyList<CartLine> lines, decimal subtotal) =>
            lines.Select(l => l.ProductId).Distinct().Count() >= BundleMinimumProducts - 1
                ? RoundMoney(subtotal * BundleDiscountRate)
                : 0m;
    }

    private sealed class BundleCountsLines : CartPricer
    {
        protected override decimal BundleDiscount(IReadOnlyList<CartLine> lines, decimal subtotal) =>
            lines.Count >= BundleMinimumProducts ? RoundMoney(subtotal * BundleDiscountRate) : 0m;
    }

    private sealed class BankersRounding : CartPricer
    {
        protected override decimal RoundMoney(decimal amount) => Math.Round(amount, 2, MidpointRounding.ToEven);
    }

    private sealed class CouponCaseSensitive : CartPricer
    {
        protected override decimal CouponDiscount(string? code, decimal subtotal, decimal afterBundleDiscount)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return 0m;
            }

            if (code.Trim() != CouponCode)
            {
                throw new ArgumentException("Unknown coupon code.", nameof(code));
            }

            return afterBundleDiscount >= CouponMinimum ? CouponAmount : 0m;
        }
    }

    private sealed class CouponCheckedBeforeBundle : CartPricer
    {
        protected override decimal CouponDiscount(string? code, decimal subtotal, decimal afterBundleDiscount) =>
            base.CouponDiscount(code, subtotal, afterBundleDiscount: subtotal);
    }

    private sealed class UnknownCouponIgnored : CartPricer
    {
        protected override decimal CouponDiscount(string? code, decimal subtotal, decimal afterBundleDiscount) =>
            string.Equals(code?.Trim(), CouponCode, StringComparison.OrdinalIgnoreCase) && afterBundleDiscount >= CouponMinimum
                ? CouponAmount
                : 0m;
    }

    private sealed class FreeShippingAboveOnly : CartPricer
    {
        protected override decimal Shipping(decimal afterDiscounts) =>
            afterDiscounts > FreeShippingMinimum ? 0m : ShippingFee;
    }

    private sealed class EmptyCartChargesShipping : CartPricer
    {
        protected override CartTotal EmptyCart() => new(0m, 0m, ShippingFee, ShippingFee);
    }

    // ── StockService mutants ────────────────────────────────────────────────────────────────

    private sealed class LowStockExclusive(string cs) : StockService(cs)
    {
        protected override string LowStockSql => base.LowStockSql.Replace("<= @threshold", "< @threshold");
    }

    private sealed class LowStockIncludesDiscontinued(string cs) : StockService(cs)
    {
        protected override string LowStockSql => base.LowStockSql.Replace("IsDiscontinued = 0 AND ", "");
    }

    private sealed class LowStockOrderedByName(string cs) : StockService(cs)
    {
        protected override string LowStockSql => base.LowStockSql.Replace("ORDER BY StockQuantity, Name", "ORDER BY Name");
    }

    private sealed class RestockAllowsZero(string cs) : StockService(cs)
    {
        protected override void ValidateRestockQuantity(int quantity)
        {
            if (quantity < 0 || quantity > MaxRestock)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity));
            }
        }
    }

    private sealed class RestockAllowsTooMany(string cs) : StockService(cs)
    {
        protected override void ValidateRestockQuantity(int quantity)
        {
            if (quantity < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity));
            }
        }
    }

    private sealed class RestockOverwrites(string cs) : StockService(cs)
    {
        protected override string RestockSql =>
            base.RestockSql.Replace("StockQuantity = StockQuantity + @quantity", "StockQuantity = @quantity");
    }

    private sealed class MissingProductReturnsZero(string cs) : StockService(cs)
    {
        protected override int OnMissingProduct(int productId) => 0;
    }
}
