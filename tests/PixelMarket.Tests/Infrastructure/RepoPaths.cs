namespace PixelMarket.Tests.Infrastructure;

/// <summary>Finds the repo root by walking up from the test's bin folder to CSharpSqlPractice.sln.</summary>
public static class RepoPaths
{
    public static string Root { get; } = FindRoot();

    public static string ExercisesProject => Path.Combine(Root, "src", "PixelMarket.Exercises");

    public static string Relative(string path) => Path.GetRelativePath(Root, path).Replace('\\', '/');

    private static string FindRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "CSharpSqlPractice.sln")))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException("Could not find CSharpSqlPractice.sln above " + AppContext.BaseDirectory);
    }
}
