using System.Reflection;
using AocLib;
using BenchmarkDotNet.Attributes;

namespace Aoc2026.Benchmarks;

/// <summary>
/// Generieke benchmark voor elke dag: inlezen, parsen, beide parts en alles samen.
/// Welke dagen: zie <see cref="Program"/> (<c>--day</c>).
/// </summary>
[MemoryDiagnoser]
public class DayBenchmarks
{
    public const string DayEnvironmentVariable = "AOC_BENCH_DAY";

    private Type _type = null!;
    private int _year;
    private int _dayNumber;
    private InputLease _input;
    private DayBase _day = null!;

    [ParamsSource(nameof(Days))]
    public string Day { get; set; } = "";

    public static IEnumerable<string> Days()
    {
        var days = AllDayTypes().Select(t => t.Name).ToList();
        var selected = Environment.GetEnvironmentVariable(DayEnvironmentVariable);
        return selected switch
        {
            null or "" => days.TakeLast(1),                          // standaard: laatste dag
            "all" => days,
            _ => days.Where(d => d == $"Day{selected}"),
        };
    }

    private static IEnumerable<Type> AllDayTypes() =>
        typeof(Day1).Assembly.GetTypes()
            .Where(t => t.IsSubclassOf(typeof(DayBase)) && !t.IsAbstract)
            .OrderBy(DayBase.GetDayNumber);

    [GlobalSetup]
    public void Setup()
    {
        Environment.CurrentDirectory = typeof(DayBenchmarks).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .Single(a => a.Key == "AocWorkingDirectory").Value!;

        _type = AllDayTypes().Single(t => t.Name == Day);
        _year = DayBase.GetYear(_type);
        _dayNumber = DayBase.GetDayNumber(_type);
        _input = AocClient.Shared.Load(_year, _dayNumber);
        _day = DayBase.Create(_type, _input);
    }

    [GlobalCleanup]
    public void Cleanup() => _input.Dispose();

    [Benchmark]
    public int Input()
    {
        using var input = AocClient.Shared.Load(_year, _dayNumber);
        return input.Span.Length;
    }

    [Benchmark]
    public DayBase Parse() => DayBase.Create(_type, _input);

    // Let op: RunPart1/2 boxen een int/long-antwoord (24 B); dat zit niet in je eigen Part1/Part2.
    [Benchmark]
    public object? Part1() => _day.RunPart1();

    [Benchmark]
    public object? Part2() => _day.RunPart2();

    [Benchmark(Description = "Totaal")]
    public (object?, object?) Total()
    {
        using var input = AocClient.Shared.Load(_year, _dayNumber);
        var day = DayBase.Create(_type, input);
        return (day.RunPart1(), day.RunPart2());
    }
}
