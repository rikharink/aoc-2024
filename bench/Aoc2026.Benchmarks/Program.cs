using Aoc2026.Benchmarks;
using BenchmarkDotNet.Running;

// Gebruik:
//   dotnet run -c Release --project bench/Aoc2026.Benchmarks                 → laatste dag
//   dotnet run -c Release --project bench/Aoc2026.Benchmarks -- --day 1      → dag 1
//   dotnet run -c Release --project bench/Aoc2026.Benchmarks -- --day all    → alle dagen
// Overige argumenten gaan door naar BenchmarkDotNet (bijv. --filter *Parse*, --job short).

#if DEBUG
Console.Error.WriteLine("Benchmarks moeten in Release draaien: dotnet run -c Release --project bench/Aoc2026.Benchmarks");
return 1;
#endif

var rest = new List<string>();
for (var i = 0; i < args.Length; i++)
{
    if (args[i] == "--day" && i + 1 < args.Length)
    {
        // Via een environment variable, zodat ook de aparte benchmarkprocessen hem zien.
        Environment.SetEnvironmentVariable(DayBenchmarks.DayEnvironmentVariable, args[++i]);
    }
    else
    {
        rest.Add(args[i]);
    }
}

BenchmarkSwitcher.FromAssembly(typeof(DayBenchmarks).Assembly)
    .Run(rest.Count == 0 ? ["--filter", "*"] : rest.ToArray());
return 0;
