using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using PixelMarket.Database;

namespace PixelMarket.Tests.Infrastructure;

/// <summary>Reads your .sql exercise files straight from src/ (no rebuild needed) and runs them.</summary>
public static partial class SqlExercise
{
    /// <summary>Reads an exercise file and fails the test with a clear message if it has no SQL in it yet.</summary>
    public static string ReadAttempt(string module, string fileName)
    {
        var path = Path.Combine(RepoPaths.ExercisesProject, module, fileName);
        if (!File.Exists(path))
        {
            Assert.Fail($"Can't find {RepoPaths.Relative(path)}. Was it renamed or moved?");
        }

        var sql = File.ReadAllText(path);
        if (string.IsNullOrWhiteSpace(Comments().Replace(sql, "")))
        {
            Assert.Fail($"Not attempted yet: open {RepoPaths.Relative(path)} and write your SQL under the comment.");
        }

        return sql;
    }

    /// <summary>Runs an exercise file and returns the rows of its last batch.</summary>
    public static async Task<ResultTable> RunAsync(string connectionString, string module, string fileName) =>
        await QueryAsync(connectionString, ReadAttempt(module, fileName));

    /// <summary>Runs a script (GO separators allowed) and returns the first result set of its last batch.</summary>
    public static async Task<ResultTable> QueryAsync(string connectionString, string script)
    {
        var batches = DatabaseInstaller.SplitBatches(script);
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        foreach (var batch in batches.Take(batches.Count - 1))
        {
            await using var setup = new SqlCommand(batch, connection);
            await setup.ExecuteNonQueryAsync();
        }

        await using var command = new SqlCommand(batches[^1], connection);
        await using var reader = await command.ExecuteReaderAsync();
        if (reader.FieldCount == 0)
        {
            Assert.Fail("Your SQL ran but returned no result set. Does it end with a SELECT?");
        }

        var columns = Enumerable.Range(0, reader.FieldCount).Select(reader.GetName).ToList();
        var rows = new List<object?[]>();
        while (await reader.ReadAsync())
        {
            var values = new object?[reader.FieldCount];
            reader.GetValues(values!);
            rows.Add(values);
        }

        return new ResultTable(columns, rows);
    }

    /// <summary>Runs a script for its side effects (for example CREATE INDEX).</summary>
    public static Task ExecuteAsync(string connectionString, string script) =>
        DatabaseInstaller.RunScriptAsync(connectionString, script);

    [GeneratedRegex(@"/\*.*?\*/|--[^\r\n]*", RegexOptions.Singleline)]
    private static partial Regex Comments();
}
