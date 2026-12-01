// ReSharper disable VirtualMemberCallInConstructor

using System.Collections.Concurrent;
using System.Reflection;
using System.Text;

namespace AocLib;

/// <summary>
/// Niet-generieke basis: input ophalen en parsen. De runner vindt dagen via dit type.
/// Erf niet direct hiervan, maar van <see cref="Day{T}"/>, <see cref="Day{TPart1,TPart2}"/> of <see cref="Day"/>.
/// </summary>
/// <remarks>
/// Parsen kan op twee manieren:
/// <list type="bullet">
/// <item><see cref="ParseInput()"/> met <see cref="Input"/> als string (makkelijk, standaard).</item>
/// <item><see cref="ParseInput(ReadOnlySpan{byte})"/> op de ruwe bytes (allocatievrij); <see cref="Input"/> is dan niet beschikbaar.</item>
/// </list>
/// </remarks>
public abstract class DayBase
{
    // Door de runner vooraf ingelezen input, zodat inlezen los gemeten kan worden.
    [ThreadStatic] private static InputLease? _preloaded;

    private static readonly ConcurrentDictionary<Type, ConstructorInvoker> Constructors = new();

    private string? _input;

    private protected DayBase(string? input)
    {
        if (input is not null)
        {
            _input = input;
            using var lease = InputLease.FromString(input);
            ParseInput(lease.Span);
        }
        else if (_preloaded is { } preloaded)
        {
            _preloaded = null;
            ParseInput(preloaded.Span);
        }
        else
        {
            using var lease = AocClient.Shared.Load(Year, DayNumber);
            ParseInput(lease.Span);
        }
    }

    /// <summary>De input als string. Alleen beschikbaar als de dag niet zelf de bytes parset.</summary>
    protected string Input => _input ?? throw new InvalidOperationException(
        $"{GetType().Name} parset de input als bytes via ParseInput(ReadOnlySpan<byte>); Input is daarom niet beschikbaar.");

    public int DayNumber => GetDayNumber(GetType());

    /// <summary>Puzzle year, derived from the namespace (e.g. <c>Aoc2026</c> → 2026).</summary>
    public int Year => GetYear(GetType());

    public static int GetDayNumber(Type dayType) => int.Parse(dayType.Name.Replace("Day", ""));
    public static int GetYear(Type dayType) => int.Parse(dayType.Namespace!.Replace("Aoc", ""));

    /// <summary>
    /// Parse de ruwe input (bytes, meestal ASCII). De span is alleen geldig tijdens deze aanroep.
    /// Standaard: omzetten naar <see cref="Input"/> en <see cref="ParseInput()"/> aanroepen.
    /// </summary>
    protected virtual void ParseInput(ReadOnlySpan<byte> input)
    {
        _input ??= Encoding.UTF8.GetString(input);
        ParseInput();
    }

    /// <summary>Parse <see cref="Input"/> als string.</summary>
    protected virtual void ParseInput()
    {
    }

    /// <summary>Maak een dag met al ingelezen input (voor runner en benchmarks). De aanroeper blijft eigenaar van <paramref name="input"/>.</summary>
    public static DayBase Create(Type dayType, InputLease input)
    {
        var constructor = Constructors.GetOrAdd(dayType, static t => ConstructorInvoker.Create(
            t.GetConstructor([typeof(string)])
            ?? throw new InvalidOperationException($"{t.Name} heeft geen constructor (string? input = null).")));

        _preloaded = input;
        try
        {
            return (DayBase)constructor.Invoke((object?)null);
        }
        finally
        {
            _preloaded = null;
        }
    }

    // Ongetypeerde toegang voor tooling (runner, benchmarks). Gebruik in eigen code Part1()/Part2().
    public abstract object? RunPart1();
    public abstract object? RunPart2();
}

/// <summary>Dag waarvan de parts verschillende types teruggeven.</summary>
public abstract class Day<TPart1, TPart2>(string? input = null) : DayBase(input)
{
    public abstract TPart1 Part1();
    public abstract TPart2 Part2();

    public sealed override object? RunPart1() => Part1();
    public sealed override object? RunPart2() => Part2();
}

/// <summary>Dag waarvan beide parts hetzelfde type teruggeven, bijv. <c>Day&lt;int&gt;</c> of <c>Day&lt;long&gt;</c>.</summary>
public abstract class Day<T>(string? input = null) : Day<T, T>(input);

/// <summary>Dag met string-antwoorden.</summary>
public abstract class Day(string? input = null) : Day<string>(input);
