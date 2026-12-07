# Module 06: Writing xUnit tests

In Modules 01 to 05 the tests were given and you wrote the code. Here it's the other way round: the code is written and correct, and you write the tests.

How do you know your tests are any good? The grader runs them against the real code, where they must all pass. Then it runs them against 17 **mutants**: copies of the code with one small bug planted in each. A good test suite fails on every mutant. A mutant that your tests still pass is a bug your tests would have let through. This is called **mutation testing**.

The code under test:

- [`CartPricer.cs`](CartPricer.cs): part A, pure C# with no database. Unit tests.
- [`StockService.cs`](StockService.cs): part B, which reads and updates `dbo.Products`. Integration tests against a real database.

Your files are in [`tests/PixelMarket.MyTests`](../../../tests/PixelMarket.MyTests): `CartPricerTests.cs` (one example test to start from) and `StockServiceTests.cs` (empty).

## Grading your tests

```powershell
dotnet run --project tests/PixelMarket.TestGrader
```

Or **Terminal → Run Task → Grade my Module 06 tests**. To grade one part at a time, add `-- cart` or `-- stock`:

```powershell
dotnet run --project tests/PixelMarket.TestGrader -- cart
```

The grader prints `caught` or `MISSED` for each mutant, and a hint for each one you missed. A full run takes about half a minute. You can also run your tests on their own like any others: `dotnet test tests/PixelMarket.MyTests`.

Two rules make the grading work:

1. **Get the objects from `Subjects`.** Use `Subjects.CartPricer()` and `Subjects.StockService(connectionString)`, never `new CartPricer()`. That's how the grader swaps in a mutant.
2. **Don't read [`Mutants.cs`](../../../tests/PixelMarket.TestGrader/Mutants.cs) first.** It lists every planted bug. Write your tests from the rules below, as you would at work, and only look once you're stuck.

## Part A: the CartPricer rules

`Price(lines, couponCode)` returns a `CartTotal(Subtotal, Discount, Shipping, Total)`.

1. **Validation.** Every line's `Quantity` must be 1 to 99, and its `UnitPrice` must not be negative. Otherwise `Price` throws `ArgumentOutOfRangeException`.
2. **Empty cart.** An empty cart costs nothing: every field is 0, shipping included.
3. **Subtotal** is the sum of `UnitPrice × Quantity` over the lines.
4. **Bundle discount.** A cart with 3 or more *different* products (by `ProductId`) gets 10% off the subtotal. The discount is rounded to 2 decimal places, with halves rounded away from zero (0.125 becomes 0.13).
5. **Coupon.** The only valid code is `SAVE5`. It takes 5.00 off when the amount left *after* the bundle discount is at least 25.00; below that it's accepted but does nothing.
   - Case and surrounding spaces don't matter: `save5` and `" SAVE5 "` both work.
   - `null`, `""` or only spaces means no coupon.
   - Any other code throws `ArgumentException`.
6. **Discount** is the bundle discount plus the coupon discount.
7. **Shipping** is free when the amount after all discounts is 50.00 or more. Otherwise it's 4.99.
8. **Total** is `Subtotal - Discount + Shipping`.

## Part B: the StockService rules

`StockService` talks to `dbo.Products` through Dapper.

1. **`GetLowStockAsync(threshold)`** returns the products that are not discontinued and have `threshold` or fewer in stock, ordered by `StockQuantity` (lowest first), then `Name`. A negative threshold throws `ArgumentOutOfRangeException`.
2. **`RestockAsync(productId, quantity)`** *adds* `quantity` to the product's stock, saves it, and returns the new stock level. `quantity` must be 1 to 1000, otherwise it throws `ArgumentOutOfRangeException`. A product that doesn't exist throws `KeyNotFoundException`.

The seed data has everything you need. For example, the products with the least stock include Rust & Rivet (12), Saltwind Saga (15), Harbor Lords (18) and Hollow Lanterns (20), and two discontinued products have 0. Look at the rest in SSMS or with a quick query (see the main README).

## xUnit, the parts you'll use

- **`[Fact]`**: a test with no parameters.
- **`[Theory]` + `[InlineData(...)]`**: one test method run once per row of data. Ideal for boundaries: test 0, 1, 99 and 100 for a "1 to 99" rule. `[MemberData(nameof(...))]` takes the rows from a static property instead, for data that `InlineData` can't hold (like `decimal`, or arrays of records).
- **Assertions**: `Assert.Equal(expected, actual)`, `Assert.True`, `Assert.Empty`, `Assert.Single`, `Assert.Contains`. Records compare by value, so `Assert.Equal(new CartTotal(...), total)` checks all four fields at once, and two lists of records compare item by item, in order.
- **Exceptions**: `Assert.Throws<T>(() => ...)` for synchronous code, `await Assert.ThrowsAsync<T>(() => ...)` for `async` code. Both fail if a *different* exception type is thrown, or none.
- **Arrange / Act / Assert**: set up, do one thing, check the result. One behavior per test, and a name that says which: `Coupon_IsIgnored_BelowMinimum` tells you what broke without opening the test.
- **Exact numbers.** Pick inputs where you can work out the answer by hand, and assert the exact value. A test that only checks `Total > 0` catches almost nothing.

### Tests that use a database

xUnit creates a **new instance of the test class for every test**, so the constructor and fields run once per test. For something expensive that should happen once, like creating a database, use a **class fixture**:

1. Write a fixture class. Give it a `ConnectionString` property set to `DatabaseInstaller.ConnectionString("PixelMarket_MyTests")`, and make it implement `IAsyncLifetime`. In `InitializeAsync`, create the database with `DatabaseInstaller.CreateAsync("PixelMarket_MyTests", includeProductViews: false)`. That builds the schema and seed data in a couple of seconds. (`includeProductViews: false` skips the 200,000-row table you don't need here.) `DisposeAsync` can just return `Task.CompletedTask`.
2. Make your test class implement `IClassFixture<YourFixture>` and take the fixture as a constructor parameter. xUnit creates the fixture once, before the class's first test, and passes the same instance to every test.
3. **Keep the tests independent.** A restock test changes the data, and the next test must not see that change: xUnit doesn't promise any order. Implement `IAsyncLifetime` on the test class too, and in its `DisposeAsync`, which runs after every test, call `DatabaseInstaller.ReseedAsync(connectionString)` to put the seed data back.
4. To check what's really in the table after a change, open a `SqlConnection` to the same connection string in your test and query it. That's the difference between "the method returned 50" and "the database now holds 50".

`ICollectionFixture` does the same as `IClassFixture`, but shares one fixture between several test classes. The main test project uses it (see `tests/PixelMarket.Tests/Infrastructure`) if you want an example.

The tests use their own database, `PixelMarket_MyTests`, so they never touch the `PixelMarket` playground or `PixelMarket_Tests`.

## Hints

- Each rule above with a number in it has two sides: test just inside and just outside it.
- When two rules interact, like the coupon minimum and the bundle discount, find an input where the order they're applied in changes the answer.
- For a list result, the order is part of the rule. So is what's left out.
- If the grader says your tests fail against the *real* code, the test is wrong, not the code. Recheck your arithmetic against the rules.
