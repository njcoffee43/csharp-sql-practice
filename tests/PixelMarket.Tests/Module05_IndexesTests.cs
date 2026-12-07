using PixelMarket.Tests.Infrastructure;
using static PixelMarket.Tests.Infrastructure.ResultTable;

namespace PixelMarket.Tests;

/// <summary>
/// Tests for src/PixelMarket.Exercises/Module05_Indexes. These read the estimated execution plan
/// (SET SHOWPLAN_XML ON) and check which operators SQL Server chose.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class Module05_IndexesTests(DatabaseFixture db) : IAsyncLifetime
{
    private const string Module = "Module05_Indexes";

    private const string DropNonclusteredIndexes = """
        DECLARE @sql nvarchar(max) = N'';
        SELECT @sql += N'DROP INDEX ' + QUOTENAME(name) + N' ON dbo.ProductViews; '
        FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.ProductViews') AND type IN (2, 6);
        EXEC sys.sp_executesql @sql;
        """;

    private const string I01TargetQuery = """
        SELECT ViewedAt, Source
        FROM dbo.ProductViews
        WHERE ProductId = 7
          AND ViewedAt >= '2025-06-01' AND ViewedAt < '2025-07-01'
        ORDER BY ViewedAt;
        """;

    private const string I02OriginalQuery = """
        SELECT COUNT(*) AS Views
        FROM dbo.ProductViews
        WHERE YEAR(ViewedAt) = 2025 AND MONTH(ViewedAt) = 3;
        """;

    // Reads a whole table or index. (A "Constant Scan" is different: it reads no table at all.)
    private static bool IsTableOrIndexScan(PlanOperator o) =>
        o.PhysicalOp is "Clustered Index Scan" or "Index Scan" or "Table Scan";

    public Task InitializeAsync() => SqlExercise.ExecuteAsync(db.ConnectionString, DropNonclusteredIndexes);

    public Task DisposeAsync() => SqlExercise.ExecuteAsync(db.ConnectionString, DropNonclusteredIndexes);

    [Fact]
    public async Task I01_CoveringIndex_GivesASeekWithNoLookupOrSort()
    {
        var script = SqlExercise.ReadAttempt(Module, "I01_covering_index.sql");
        await SqlExercise.ExecuteAsync(db.ConnectionString, script);

        var plan = await QueryPlan.EstimateAsync(db.ConnectionString, I01TargetQuery);

        var problems = new List<string>();
        if (!plan.Has(o => o.PhysicalOp == "Index Seek" && o.Table == "[ProductViews]"))
        {
            problems.Add("- no Index Seek on a nonclustered index of ProductViews");
        }
        else if (!plan.Has(o => o.PhysicalOp == "Index Seek"
                     && o.SeekColumns.Contains("ProductId") && o.SeekColumns.Contains("ViewedAt")))
        {
            problems.Add("- a seek that uses only some of the filter: it should narrow by ProductId AND ViewedAt, " +
                         "so it reads only the rows it returns (think about key column order)");
        }

        if (plan.Has(o => o.IsLookup || o.PhysicalOp is "Key Lookup" or "RID Lookup"))
        {
            problems.Add("- a Key Lookup: the index doesn't contain every column the query reads");
        }

        if (plan.Has(o => o.PhysicalOp == "Sort"))
        {
            problems.Add("- a Sort: the index doesn't return rows already ordered by ViewedAt");
        }

        if (plan.Has(IsTableOrIndexScan))
        {
            problems.Add("- a scan: SQL Server still reads a whole index");
        }

        Assert.True(problems.Count == 0,
            $"The plan has:{Environment.NewLine}{string.Join(Environment.NewLine, problems)}" +
            $"{Environment.NewLine}{Environment.NewLine}Operators in the plan:{Environment.NewLine}{plan}");
    }

    [Fact]
    public async Task I02_SargableRewrite_ReturnsTheSameCountAndSeeks()
    {
        await SqlExercise.ExecuteAsync(db.ConnectionString,
            "CREATE INDEX IX_ProductViews_ViewedAt ON dbo.ProductViews (ViewedAt);");
        var script = SqlExercise.ReadAttempt(Module, "I02_sargable_rewrite.sql");

        var expected = await SqlExercise.QueryAsync(db.ConnectionString, I02OriginalQuery);
        var actual = await SqlExercise.QueryAsync(db.ConnectionString, script);
        actual.ShouldMatch(["Views"], Row(expected.Rows[0][0]));

        var plan = await QueryPlan.EstimateAsync(db.ConnectionString, script);
        Assert.True(
            plan.Has(o => o.PhysicalOp == "Index Seek" && o.Index == "[IX_ProductViews_ViewedAt]")
                && !plan.Has(IsTableOrIndexScan),
            $"Expected an Index Seek on IX_ProductViews_ViewedAt and no scans. Operators in the plan:{Environment.NewLine}{plan}");
    }
}
