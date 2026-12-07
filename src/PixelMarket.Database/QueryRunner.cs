using System.Globalization;
using System.Text;
using Microsoft.Data.SqlClient;

namespace PixelMarket.Database;

/// <summary>
/// Runs a .sql file against a database and prints every result set as a text table, plus any messages
/// (PRINT, SET STATISTICS IO/TIME, row counts). Used by "dotnet run --project src/PixelMarket.Database -- query file.sql".
/// </summary>
public static class QueryRunner
{
    private const int MaxRowsShown = 200;

    public static async Task<int> RunFileAsync(string connectionString, string path, TextWriter output)
    {
        if (!File.Exists(path))
        {
            output.WriteLine($"File not found: {path}");
            return 1;
        }

        var batches = DatabaseInstaller.SplitBatches(await File.ReadAllTextAsync(path));
        if (batches.Count == 0)
        {
            output.WriteLine("The file has no SQL in it yet.");
            return 0;
        }

        await using var connection = new SqlConnection(connectionString);
        connection.InfoMessage += (_, e) => output.WriteLine(e.Message);
        await connection.OpenAsync();

        var printedResults = false;
        foreach (var batch in batches)
        {
            await using var command = new SqlCommand(batch, connection) { CommandTimeout = 120 };
            try
            {
                await using var reader = await command.ExecuteReaderAsync();
                do
                {
                    if (reader.FieldCount > 0)
                    {
                        await PrintResultSetAsync(reader, output);
                        printedResults = true;
                    }
                }
                while (await reader.NextResultAsync());
            }
            catch (SqlException ex)
            {
                foreach (SqlError error in ex.Errors)
                {
                    output.WriteLine($"Error on line {error.LineNumber}: {error.Message}");
                }

                return 1;
            }
        }

        if (!printedResults)
        {
            output.WriteLine("Done. Nothing returned rows: is there a SELECT in the file yet?");
        }

        return 0;
    }

    private static async Task PrintResultSetAsync(SqlDataReader reader, TextWriter output)
    {
        var columns = Enumerable.Range(0, reader.FieldCount)
            .Select(i => string.IsNullOrEmpty(reader.GetName(i)) ? "(no column name)" : reader.GetName(i))
            .ToArray();

        var rows = new List<string[]>();
        var total = 0;
        while (await reader.ReadAsync())
        {
            total++;
            if (rows.Count < MaxRowsShown)
            {
                rows.Add(Enumerable.Range(0, reader.FieldCount).Select(i => Format(reader.GetValue(i))).ToArray());
            }
        }

        var widths = columns.Select((c, i) => Math.Max(c.Length, rows.Select(r => r[i].Length).DefaultIfEmpty(0).Max()))
            .Select(w => Math.Min(w, 60))
            .ToArray();

        var text = new StringBuilder().AppendLine();
        AppendRow(columns);
        AppendRow(widths.Select(w => new string('-', w)).ToArray());
        rows.ForEach(AppendRow);
        text.Append(total == 1 ? "(1 row)" : $"({total} rows)");
        if (total > rows.Count)
        {
            text.Append($", showing the first {rows.Count}");
        }

        output.WriteLine(text.AppendLine().ToString());

        void AppendRow(string[] cells) =>
            text.AppendLine(string.Join(" | ", cells.Select((c, i) => Fit(c, widths[i]))));
    }

    private static string Fit(string value, int width) =>
        value.Length > width ? value[..(width - 3)] + "..." : value.PadRight(width);

    private static string Format(object value) => value switch
    {
        DBNull => "NULL",
        DateTime time when time.TimeOfDay == TimeSpan.Zero => time.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        DateTime time => time.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
        bool flag => flag ? "1" : "0",
        byte[] bytes => "0x" + Convert.ToHexString(bytes.Length > 16 ? bytes[..16] : bytes) + (bytes.Length > 16 ? "..." : ""),
        IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? "",
    };
}
