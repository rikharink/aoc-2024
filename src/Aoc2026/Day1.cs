namespace Aoc2026;

public sealed class Day1(string? input = null) : Day<int>(input)
{
    private int part1;
    private int part2;

    protected override void ParseInput(ReadOnlySpan<byte> s)
    {
        var newline = s.IndexOf((byte)'\n');
        var width = newline < 0 ? s.Length : newline > 0 && s[newline - 1] == '\r' ? newline - 1 : newline;
        var stride = newline < 0 ? s.Length + 1 : newline + 1;
        if (width is < 1 or > 3) throw new FormatException("Verwacht regels van 1 t/m 3 cijfers.");

        Span<int> counts = stackalloc int[1000];
        if (width == 3)
        {
            for (var i = 0; i + 3 <= s.Length; i += stride)
            {
                counts[s[i] * 100 + s[i + 1] * 10 + s[i + 2] - '0' * 111]++;
            }
        }
        else
        {
            for (var i = 0; i + width <= s.Length; i += stride)
            {
                var number = 0;
                for (var k = 0; k < width; k++) number = number * 10 + (s[i + k] - '0');
                counts[number]++;
            }
        }

        int t0 = 0, t1 = 0, t2 = 0, tc0 = 0, tc1 = 0, tc2 = 0;
        int b0 = 0, b1 = 0, b2 = 0, bc0 = int.MaxValue, bc1 = int.MaxValue, bc2 = int.MaxValue;

        for (var number = 0; number < counts.Length; number++)
        {
            var c = counts[number];
            if (c == 0) continue;

            if (c > tc2)
            {
                if (c > tc1)
                {
                    (tc2, t2) = (tc1, t1);
                    if (c > tc0) { (tc1, t1) = (tc0, t0); (tc0, t0) = (c, number); }
                    else (tc1, t1) = (c, number);
                }
                else (tc2, t2) = (c, number);
            }

            if (c < bc2)
            {
                if (c < bc1)
                {
                    (bc2, b2) = (bc1, b1);
                    if (c < bc0) { (bc1, b1) = (bc0, b0); (bc0, b0) = (c, number); }
                    else (bc1, b1) = (c, number);
                }
                else (bc2, b2) = (c, number);
            }
        }

        part1 = t0 * t1 * t2;
        part2 = b0 * b1 * b2;
    }

    public override int Part1() => part1;
    public override int Part2() => part2;
}
