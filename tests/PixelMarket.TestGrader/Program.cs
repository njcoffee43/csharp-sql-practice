using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using PixelMarket.TestGrader;

// Module 06 grader. See the README in src/PixelMarket.Exercises/Module06_Testing.
//
//   dotnet run --project tests/PixelMarket.TestGrader            grade against every mutant
//   dotnet run --project tests/PixelMarket.TestGrader -- cart    part A only (CartPricer)
//   dotnet run --project tests/PixelMarket.TestGrader -- stock   part B only (StockService)

var scope = args.Length > 0 ? args[0].ToLowerInvariant() : "all";
var mutants = scope switch
{
    "cart" => MutantCatalog.All.Where(m => m.IsCart).ToList(),
    "stock" => MutantCatalog.All.Where(m => !m.IsCart).ToList(),
    "all" => MutantCatalog.All.ToList(),
    _ => null,
};
if (mutants is null)
{
    Console.Error.WriteLine("Usage: dotnet run --project tests/PixelMarket.TestGrader [-- cart | stock]");
    return 2;
}

var root = FindRepoRoot();
var project = Path.Combine(root, "tests", "PixelMarket.MyTests");

Console.WriteLine("Building tests/PixelMarket.MyTests...");
var build = RunDotnet(["build", project, "-nologo", "-v", "q"], mutant: null);
if (build.ExitCode != 0)
{
    Console.WriteLine(build.Output);
    Console.WriteLine("Your test project doesn't build. Fix the errors above, then run the grader again.");
    return 1;
}

Console.WriteLine("Running your tests against the real code...");
var real = RunDotnet(["test", project, "--no-build", "--nologo"], mutant: null);
var (failed, passed) = ParseCounts(real.Output);
if (real.ExitCode != 0 || failed > 0)
{
    Console.WriteLine(Failures(real.Output));
    Console.WriteLine();
    Console.WriteLine($"{failed} of your tests fail against the REAL code, which is correct. A test that fails on");
    Console.WriteLine("correct code is a wrong test: fix those first (check the rules in the README).");
    return 1;
}

if (passed == 0)
{
    Console.WriteLine("No tests found yet. Add some to tests/PixelMarket.MyTests, then run the grader again.");
    return 1;
}

Console.WriteLine($"  {passed} test(s) pass. Good: now let's see which bugs they catch.");
Console.WriteLine();
Console.WriteLine($"Running your tests against {mutants.Count} mutant(s), each with one planted bug...");

var missed = new List<Mutant>();
foreach (var mutant in mutants)
{
    var stopwatch = Stopwatch.StartNew();
    var run = RunDotnet(["test", project, "--no-build", "--nologo"], mutant.Id);
    var caught = run.ExitCode != 0;
    if (!caught)
    {
        missed.Add(mutant);
    }

    Console.WriteLine($"  {mutant.Id,-4} {(caught ? "caught" : "MISSED"),-7} ({stopwatch.Elapsed.TotalSeconds:0}s)");
}

Console.WriteLine();
Console.WriteLine($"Score: {mutants.Count - missed.Count} of {mutants.Count} mutants caught.");
if (missed.Count == 0)
{
    Console.WriteLine(scope == "all"
        ? "Every planted bug was caught. Module 06 is done!"
        : $"Every planted bug in this part was caught.");
    return 0;
}

Console.WriteLine();
Console.WriteLine("A hint for each bug your tests missed (Mutants.cs names the exact bug, if you're stuck):");
foreach (var mutant in missed)
{
    Console.WriteLine($"  {mutant.Id,-4} {mutant.Hint}");
}

return 1;

static (int Failed, int Passed) ParseCounts(string output)
{
    var match = Regex.Match(output, @"Failed:\s+(\d+),\s+Passed:\s+(\d+)");
    return match.Success ? (int.Parse(match.Groups[1].Value), int.Parse(match.Groups[2].Value)) : (0, 0);
}

static string Failures(string output) =>
    string.Join(Environment.NewLine, output.Split('\n')
        .Where(line => !Regex.IsMatch(line, @"^\s+at ") && !string.IsNullOrWhiteSpace(line))
        .SkipWhile(line => !line.TrimStart().StartsWith("Failed ", StringComparison.Ordinal))
        .Select(line => line.TrimEnd()));

static (int ExitCode, string Output) RunDotnet(IEnumerable<string> arguments, string? mutant)
{
    var info = new ProcessStartInfo("dotnet")
    {
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        UseShellExecute = false,
    };
    foreach (var argument in arguments)
    {
        info.ArgumentList.Add(argument);
    }

    info.Environment.Remove(Subjects.MutantVariable);
    if (mutant is not null)
    {
        info.Environment[Subjects.MutantVariable] = mutant;
    }

    var output = new StringBuilder();
    using var process = new Process { StartInfo = info };
    process.OutputDataReceived += (_, e) => { if (e.Data is not null) lock (output) output.AppendLine(e.Data); };
    process.ErrorDataReceived += (_, e) => { if (e.Data is not null) lock (output) output.AppendLine(e.Data); };
    process.Start();
    process.BeginOutputReadLine();
    process.BeginErrorReadLine();
    process.WaitForExit();
    return (process.ExitCode, output.ToString());
}

static string FindRepoRoot()
{
    for (var dir = new DirectoryInfo(Directory.GetCurrentDirectory()); dir is not null; dir = dir.Parent)
    {
        if (File.Exists(Path.Combine(dir.FullName, "CSharpSqlPractice.sln")))
        {
            return dir.FullName;
        }
    }

    for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
    {
        if (File.Exists(Path.Combine(dir.FullName, "CSharpSqlPractice.sln")))
        {
            return dir.FullName;
        }
    }

    throw new InvalidOperationException("Run the grader from inside the CSharpSqlPractice folder.");
}
