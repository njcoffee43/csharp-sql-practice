using RealCartPricer = PixelMarket.Exercises.Module06_Testing.CartPricer;
using RealStockService = PixelMarket.Exercises.Module06_Testing.StockService;

namespace PixelMarket.TestGrader;

/// <summary>
/// Hands your tests the code under test. Normally that's the real class. When the grader runs your tests with
/// PIXELMARKET_MUTANT set (for example to "C3"), it's a broken copy instead, and your tests should fail.
/// Always create the classes under test through these methods, never with <c>new</c>.
/// </summary>
public static class Subjects
{
    public const string MutantVariable = "PIXELMARKET_MUTANT";

    /// <summary>The mutant id the grader set for this run, or null for the real code.</summary>
    public static string? ActiveMutant => Environment.GetEnvironmentVariable(MutantVariable) is { Length: > 0 } id ? id : null;

    public static RealCartPricer CartPricer() =>
        ActiveMutant is { } id && MutantCatalog.Find(id)?.CreateCartPricer is { } create ? create() : new RealCartPricer();

    public static RealStockService StockService(string connectionString) =>
        ActiveMutant is { } id && MutantCatalog.Find(id)?.CreateStockService is { } create
            ? create(connectionString)
            : new RealStockService(connectionString);
}
