using System.Globalization;
using System.Text;

namespace PixelMarket.Tests.Infrastructure;

/// <summary>The rows a query returned, plus an assertion that prints both tables when they differ.</summary>
public sealed class ResultTable(IReadOnlyList<string> columns, IReadOnlyList<object?[]> rows)
{
    public IReadOnlyList<string> Columns { get; } = columns;
    public IReadOnlyList<object?[]> Rows { get; } = rows;

    /// <summary>Shorthand for writing an expected row: Row("Prism Paths", 7.99m).</summary>
    public static object?[] Row(params object?[] values) => values;

    /// <summary>
    /// Checks column names (case doesn't matter), row count, row order and every value.
    /// Numbers compare by value (19.990 equals 19.99) and dates compare by day unless they have a time.
    /// </summary>
    public void ShouldMatch(string[] expectedColumns, params object?[][] expectedRows)
    {
        var expected = expectedRows.Select(row => row.Select(Format).ToArray()).ToList();
        var actual = Rows.Select(row => row.Select(Format).ToArray()).ToList();
        var problems = new List<string>();

        if (!Columns.SequenceEqual(expectedColumns, StringComparer.OrdinalIgnoreCase))
        {
            problems.Add($"Columns should be: {string.Join(", ", expectedColumns)}");
            problems.Add($"   but they are:   {string.Join(", ", Columns)}");
        }

        if (expected.Count != actual.Count)
        {
            problems.Add($"Expected {expected.Count} row(s) but got {actual.Count}.");
        }
        else
        {
            for (var i = 0; i < expected.Count; i++)
            {
                if (!expected[i].SequenceEqual(actual[i]))
                {
                    problems.Add($"Row {i + 1} is the first one that differs.");
                    break;
                }
            }
        }

        if (problems.Count == 0)
        {
            return;
        }

        var message = new StringBuilder();
        problems.ForEach(p => message.AppendLine(p));
        message.AppendLine().AppendLine("Expected:").Append(Render(expectedColumns, expected));
        message.AppendLine().AppendLine("Actual:").Append(Render(Columns, actual));
        Assert.Fail(message.ToString());
    }

    internal static string Format(object? value) => value switch
    {
        null or DBNull => "NULL",
        string text => text,
        bool flag => flag ? "1" : "0",
        DateOnly date => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        DateTime time when time.TimeOfDay == TimeSpan.Zero => time.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        DateTime time => time.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
        byte or sbyte or short or ushort or int or uint or long or ulong or decimal or float or double =>
            Convert.ToDecimal(value, CultureInfo.InvariantCulture)
                .ToString("0.############################", CultureInfo.InvariantCulture),
        _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? "",
    };

    private static string Render(IReadOnlyList<string> header, IReadOnlyList<string[]> body)
    {
        var widths = header.Select((name, i) =>
            Math.Max(name.Length, body.Select(r => i < r.Length ? r[i].Length : 0).DefaultIfEmpty(0).Max())).ToArray();

        var text = new StringBuilder();
        AppendLine(header.ToArray());
        AppendLine(widths.Select(w => new string('-', w)).ToArray());
        foreach (var row in body)
        {
            AppendLine(row);
        }

        if (body.Count == 0)
        {
            text.AppendLine("  (no rows)");
        }

        return text.ToString();

        void AppendLine(string[] cells) =>
            text.Append("  ").AppendLine(string.Join(" | ", cells.Select((c, i) => c.PadRight(i < widths.Length ? widths[i] : 0))));
    }
}
