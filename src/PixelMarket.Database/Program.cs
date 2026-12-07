using PixelMarket.Database;

// DbTool: sets up the "PixelMarket" playground database you explore in VS Code.
// The tests do not use this database; they build their own (PixelMarket_Tests) on every run.
//
//   dotnet run --project src/PixelMarket.Database             same as "reset"
//   dotnet run --project src/PixelMarket.Database -- reset    drop and recreate everything
//   dotnet run --project src/PixelMarket.Database -- reseed   reload the seed data, keep your indexes
//   dotnet run --project src/PixelMarket.Database -- info     print the connection string
//   dotnet run --project src/PixelMarket.Database -- query some.sql
//                                                            run a .sql file and print its results
//                                                            (in VS Code: Ctrl+Shift+B on an open .sql file)

var command = args.Length > 0 ? args[0].ToLowerInvariant() : "reset";
var connectionString = DatabaseInstaller.ConnectionString(DatabaseInstaller.PlaygroundDatabase);

try
{
    switch (command)
    {
        case "reset":
            await DatabaseInstaller.CreateAsync(DatabaseInstaller.PlaygroundDatabase, Console.Out);
            Console.WriteLine($"Connect with: {connectionString}");
            return 0;

        case "reseed":
            await DatabaseInstaller.ReseedAsync(connectionString);
            Console.WriteLine("Seed data reloaded.");
            return 0;

        case "info":
            Console.WriteLine(connectionString);
            return 0;

        case "query" when args.Length > 1:
            Console.WriteLine($"Running {Path.GetFileName(args[1])} on [{DatabaseInstaller.PlaygroundDatabase}]");
            return await QueryRunner.RunFileAsync(connectionString, args[1], Console.Out);

        case "query":
            Console.Error.WriteLine("Usage: query <path to a .sql file>");
            return 1;

        default:
            Console.Error.WriteLine($"Unknown command '{command}'. Use reset, reseed, info or query.");
            return 1;
    }
}
catch (Microsoft.Data.SqlClient.SqlException ex)
{
    Console.Error.WriteLine($"SQL Server error: {ex.Message}");
    Console.Error.WriteLine(
        $"Is SQL Server running? The default is LocalDB. Set {DatabaseInstaller.ServerEnvironmentVariable} to use another server.");
    return 1;
}
