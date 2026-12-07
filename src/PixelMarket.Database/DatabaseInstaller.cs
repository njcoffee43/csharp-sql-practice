using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace PixelMarket.Database;

/// <summary>
/// Creates, resets and reseeds PixelMarket databases. Provided tooling, not an exercise.
/// </summary>
public static partial class DatabaseInstaller
{
    /// <summary>Name of the database you explore by hand (VS Code, the mssql extension, etc.).</summary>
    public const string PlaygroundDatabase = "PixelMarket";

    /// <summary>Name of the throwaway database the test run creates.</summary>
    public const string TestDatabase = "PixelMarket_Tests";

    /// <summary>Environment variable that overrides the server connection (for Docker or a full SQL Server).</summary>
    public const string ServerEnvironmentVariable = "PIXELMARKET_SQL";

    private const string DefaultServerConnection =
        @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;TrustServerCertificate=true";

    /// <summary>Builds a connection string for <paramref name="database"/> on the configured server.</summary>
    public static string ConnectionString(string database)
    {
        var server = Environment.GetEnvironmentVariable(ServerEnvironmentVariable);
        var builder = new SqlConnectionStringBuilder(string.IsNullOrWhiteSpace(server) ? DefaultServerConnection : server)
        {
            InitialCatalog = database,
        };
        return builder.ConnectionString;
    }

    /// <summary>Drops <paramref name="database"/> if it exists, then creates it with the schema and all data.</summary>
    /// <param name="includeProductViews">
    /// False skips generating the 200,000 ProductViews rows (the table stays empty), which saves a few seconds
    /// when a test suite doesn't need them.
    /// </param>
    public static async Task CreateAsync(string database, TextWriter? log = null, bool includeProductViews = true)
    {
        if (!SafeDatabaseName().IsMatch(database))
        {
            throw new ArgumentException($"'{database}' is not a simple database name.", nameof(database));
        }

        log?.WriteLine($"Recreating database [{database}]...");
        SqlConnection.ClearAllPools();
        await using (var master = new SqlConnection(ConnectionString("master")))
        {
            await master.OpenAsync();
            var sql = $"""
                IF DB_ID(N'{database}') IS NOT NULL
                BEGIN
                    ALTER DATABASE [{database}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                    DROP DATABASE [{database}];
                END;
                CREATE DATABASE [{database}];
                """;
            await using var command = new SqlCommand(sql, master) { CommandTimeout = 120 };
            await command.ExecuteNonQueryAsync();
        }

        var connectionString = ConnectionString(database);
        log?.WriteLine("Creating tables...");
        await RunEmbeddedScriptAsync(connectionString, "01_schema.sql");
        log?.WriteLine("Loading seed data...");
        await RunEmbeddedScriptAsync(connectionString, "02_seed.sql");
        if (includeProductViews)
        {
            log?.WriteLine("Generating 200,000 ProductViews rows...");
            await RunEmbeddedScriptAsync(connectionString, "03_product_views.sql");
        }
        log?.WriteLine("Done.");
    }

    /// <summary>Puts the seed data back without touching the schema, indexes or ProductViews.</summary>
    public static Task ReseedAsync(string connectionString) =>
        RunEmbeddedScriptAsync(connectionString, "02_seed.sql");

    /// <summary>Runs a script that may contain several batches separated by GO lines.</summary>
    public static async Task RunScriptAsync(string connectionString, string script)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        foreach (var batch in SplitBatches(script))
        {
            await using var command = new SqlCommand(batch, connection) { CommandTimeout = 120 };
            await command.ExecuteNonQueryAsync();
        }
    }

    /// <summary>Splits a script on lines that contain only GO, the way SSMS and sqlcmd do.</summary>
    public static IReadOnlyList<string> SplitBatches(string script) =>
        GoSeparator().Split(script)
            .Where(batch => !string.IsNullOrWhiteSpace(batch))
            .ToList();

    private static Task RunEmbeddedScriptAsync(string connectionString, string name) =>
        RunScriptAsync(connectionString, ReadEmbeddedScript(name));

    private static string ReadEmbeddedScript(string name)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"Embedded script '{name}' not found.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    [GeneratedRegex(@"^\s*GO\s*(?:--.*)?$", RegexOptions.IgnoreCase | RegexOptions.Multiline)]
    private static partial Regex GoSeparator();

    [GeneratedRegex(@"^[A-Za-z0-9_]+$")]
    private static partial Regex SafeDatabaseName();
}
