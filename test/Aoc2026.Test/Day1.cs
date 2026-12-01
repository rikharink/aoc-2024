namespace Aoc2026.Test;

public class Day1Tests
{
    private const string Input = "57\n57\n55\n57\n76\n78\n57\n45\n43\n78\n43\n76\n43\n78\n57\n45\n57\n76\n43\n43\n76\n";

    [Fact]
    public void Part1()
    {
        var day = new Day1(Input);
        const int expected = 186276;
        var actual = day.Part1();
        actual.Should().Be(expected);
    }

    [Fact]
    public void Part2()
    {
        var day = new Day1(Input);
        const int expected = 193050;
        var actual = day.Part2();
        actual.Should().Be(expected);
    }

    [Fact]
    public void Idempotent()
    {
        var day = new Day1(Input);
        day.Part1().Should().Be(day.Part1());
        day.Part2().Should().Be(day.Part2());
    }
}
