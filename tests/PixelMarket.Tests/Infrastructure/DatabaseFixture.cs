using Microsoft.Data.SqlClient;
using PixelMarket.Database;

namespace PixelMarket.Tests.Infrastructure;

/// <summary>
/// Builds a fresh PixelMarket_Tests database once per test run. Every test class shares it.
/// Your playground database (PixelMarket) is never touched by the tests.
/// </summary>
public sealed class DatabaseFixture : IAsyncLifetime
{
    public string ConnectionString { get; } = DatabaseInstaller.ConnectionString(DatabaseInstaller.TestDatabase);

    public async Task InitializeAsync()
    {
        try
        {
            await DatabaseInstaller.CreateAsync(DatabaseInstaller.TestDatabase);
        }
        catch (SqlException ex)
        {
            throw new InvalidOperationException(
                "Could not create the test database. Is SQL Server LocalDB installed and working? " +
                "Try 'sqllocaldb info' in a terminal. To use another server, set the " +
                $"{DatabaseInstaller.ServerEnvironmentVariable} environment variable. SQL Server said: {ex.Message}",
                ex);
        }
    }

    public Task DisposeAsync() => Task.CompletedTask;

    /// <summary>Puts the seed data back. Test classes that write data call this after every test.</summary>
    public Task ReseedAsync() => DatabaseInstaller.ReseedAsync(ConnectionString);
}

/// <summary>
/// Every database test class joins this collection, so they share one database and run one at a time.
/// </summary>
[CollectionDefinition(Name)]
public sealed class DatabaseCollection : ICollectionFixture<DatabaseFixture>
{
    public const string Name = "Database";
}
