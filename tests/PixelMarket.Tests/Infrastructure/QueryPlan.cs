using System.Xml.Linq;
using Microsoft.Data.SqlClient;
using PixelMarket.Database;

namespace PixelMarket.Tests.Infrastructure;

/// <summary>
/// One operator from an execution plan, such as "Index Seek" on [IX_Something].
/// SeekColumns lists the columns a seek uses to find its rows, for example ProductId, ViewedAt.
/// </summary>
public sealed record PlanOperator(
    string PhysicalOp, string? Table, string? Index, bool IsLookup, IReadOnlyList<string> SeekColumns)
{
    public override string ToString() =>
        (IsLookup ? "Key Lookup" : PhysicalOp)
        + (Index is null ? "" : $" {Table}.{Index}")
        + (SeekColumns.Count == 0 ? "" : $" (seeks on {string.Join(", ", SeekColumns)})");
}

/// <summary>
/// The estimated execution plan of a query, read with SET SHOWPLAN_XML ON (the query is compiled, not run).
/// </summary>
public sealed class QueryPlan(IReadOnlyList<PlanOperator> operators)
{
    private static readonly XNamespace Showplan = "http://schemas.microsoft.com/sqlserver/2004/07/showplan";

    public IReadOnlyList<PlanOperator> Operators { get; } = operators;

    public static async Task<QueryPlan> EstimateAsync(string connectionString, string script)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        await ExecuteAsync(connection, "SET SHOWPLAN_XML ON;");

        var operators = new List<PlanOperator>();
        try
        {
            foreach (var batch in DatabaseInstaller.SplitBatches(script))
            {
                await using var command = new SqlCommand(batch, connection);
                await using var reader = await command.ExecuteReaderAsync();
                do
                {
                    while (await reader.ReadAsync())
                    {
                        operators.AddRange(Parse(reader.GetString(0)));
                    }
                }
                while (await reader.NextResultAsync());
            }
        }
        finally
        {
            await ExecuteAsync(connection, "SET SHOWPLAN_XML OFF;");
        }

        return new QueryPlan(operators);
    }

    public bool Has(Func<PlanOperator, bool> predicate) => Operators.Any(predicate);

    public override string ToString() =>
        Operators.Count == 0 ? "(empty plan)" : string.Join(Environment.NewLine, Operators.Select(o => "  " + o));

    private static IEnumerable<PlanOperator> Parse(string xml) =>
        XDocument.Parse(xml).Descendants(Showplan + "RelOp").Select(relOp =>
        {
            var scan = relOp.Element(Showplan + "IndexScan");
            var target = scan?.Element(Showplan + "Object");
            var lookup = (string?)scan?.Attribute("Lookup") is "1" or "true";
            var seekColumns = scan?.Element(Showplan + "SeekPredicates")?
                .Descendants(Showplan + "ColumnReference")
                .Where(c => c.Attribute("Table") is not null) // real columns, not constants or parameters
                .Select(c => (string?)c.Attribute("Column"))
                .OfType<string>()
                .Distinct()
                .ToList() ?? [];
            return new PlanOperator(
                (string?)relOp.Attribute("PhysicalOp") ?? "?",
                (string?)target?.Attribute("Table"),
                (string?)target?.Attribute("Index"),
                lookup,
                seekColumns);
        });

    private static async Task ExecuteAsync(SqlConnection connection, string sql)
    {
        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }
}
