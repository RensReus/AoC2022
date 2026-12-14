namespace AoC2026;

partial class Day11 : BaseDay
{
    [Example(expected: 3545, input: "acc = acc + 48 if acc < 460\nacc = 1538 - acc\nacc = 2109 - acc if acc > 1055\nacc = acc + 513\nacc = acc + -8 if acc > 1554\nacc = 3937 - acc\nacc = 4773 - acc if acc > 2385\nacc = acc + 1 if acc > 2380\nacc = 4765 - acc if acc < 2382\nacc = acc + -1 if acc < 2384\nacc = 4769 - acc if acc < 2385\nacc = acc + -359")]
    [Puzzle(expected: 5477127)]
    public static long Part1(string input)
    {
        var lines = ReadLines(input);
        var acc = 2026L;
        foreach (var line in lines)
        {
            if (GreaterThan().IsMatch(line))
            {
                var m = GreaterThan().Match(line);
                var right = long.Parse(m.Groups[2].Value);
                if (acc > right) acc = AddOrSubtract(m.Groups[1].Value, acc);
            }
            else if (LessThan().IsMatch(line))
            {
                var m = LessThan().Match(line);
                var right = long.Parse(m.Groups[2].Value);
                if (acc < right) acc = AddOrSubtract(m.Groups[1].Value, acc);
            }
            else
            {
                acc = AddOrSubtract(line, acc);
            }
        }
        return acc;
    }

    private static long AddOrSubtract(string line, long acc)
    {
        if (Add().IsMatch(line))
        {
            var m = Add().Match(line);
            acc += long.Parse(m.Groups[1].Value);
        }
        else if (Subtract().IsMatch(line))
        {
            var m = Subtract().Match(line);
            acc = long.Parse(m.Groups[1].Value) - acc;
        }
        else
        {
            throw new InvalidOperationException();
        }
        return acc;
    }

    [Example(expected: 40, input: "acc = acc + 48 if acc < 460\nacc = 1538 - acc\nacc = 2109 - acc if acc > 1055\nacc = acc + 513\nacc = acc + -8 if acc > 1554\nacc = 3937 - acc\nacc = 4773 - acc if acc > 2385\nacc = acc + 1 if acc > 2380\nacc = 4765 - acc if acc < 2382\nacc = acc + -1 if acc < 2384\nacc = 4769 - acc if acc < 2385\nacc = acc + -359")]
    [Puzzle(expected: 121508139197538)]
    public static long Part2(string input)
    {
        var lines = ReadLines(input);
        lines.Reverse();
        var possibleRanges = new List<(long Low, long High)> { (2026, 2026) };
        var counter = 0;
        foreach (var line in lines)
        {
            counter++;
            var nextPossibleRanges = new List<(long, long)>();
            if (GreaterThan().IsMatch(line))
            {
                var m = GreaterThan().Match(line);
                var right = long.Parse(m.Groups[2].Value);
                var isAdd = Add().IsMatch(m.Groups[1].Value);
                Func<long, (long, long), (long, long)> func = isAdd ? AddInverse : SubtractInverse;
                var funcMatch = isAdd ? Add().Match(m.Groups[1].Value) : Subtract().Match(m.Groups[1].Value);
                var funcValue = long.Parse(funcMatch.Groups[1].Value);
                foreach (var range in possibleRanges)
                {
                    ApplyGreaterThan(right, range, nextPossibleRanges, func, funcValue);
                }
            }
            else if (LessThan().IsMatch(line))
            {
                var m = LessThan().Match(line);
                var right = long.Parse(m.Groups[2].Value);
                var isAdd = Add().IsMatch(m.Groups[1].Value);
                Func<long, (long, long), (long, long)> func = isAdd ? AddInverse : SubtractInverse;
                var funcMatch = isAdd ? Add().Match(m.Groups[1].Value) : Subtract().Match(m.Groups[1].Value);
                var funcValue = long.Parse(funcMatch.Groups[1].Value);
                foreach (var range in possibleRanges)
                {
                    ApplyLessThan(right, range, nextPossibleRanges, func, funcValue);
                }
            }
            else
            {
                var isAdd = Add().IsMatch(line);
                Func<long, (long, long), (long, long)> func = isAdd ? AddInverse : SubtractInverse;
                var funcMatch = isAdd ? Add().Match(line) : Subtract().Match(line);
                var funcValue = long.Parse(funcMatch.Groups[1].Value);
                foreach (var range in possibleRanges)
                    nextPossibleRanges.Add(func(funcValue, range));
            }
            var combinedRanges = counter < 150 ? CombineRanges(nextPossibleRanges) : nextPossibleRanges;
            possibleRanges = combinedRanges;

        }

        return possibleRanges.Sum(x => x.High - x.Low + 1);
    }

    private static void ApplyGreaterThan(long right, (long Low, long High) range, List<(long, long)> nextPossibleRanges, Func<long, (long, long), (long, long)> func, long funcValue)
    {
        if (range.Low <= right) AddRangeToPossible(nextPossibleRanges, (range.Low, long.Min(right, range.High)));
        var (Low, High) = func(funcValue, range);
        if (High > right) AddRangeToPossible(nextPossibleRanges, (long.Max(Low, right + 1), High));
    }

    private static void ApplyLessThan(long right, (long Low, long High) range, List<(long, long)> nextPossibleRanges, Func<long, (long, long), (long, long)> func, long funcValue)
    {
        if (range.High >= right) AddRangeToPossible(nextPossibleRanges, (long.Max(range.Low, right), range.High));
        var (Low, High) = func(funcValue, range);
        if (Low < right) AddRangeToPossible(nextPossibleRanges, (Low, long.Min(right - 1, High)));
    }

    private static void AddRangeToPossible(List<(long, long)> nextPossibleRanges, (long Low, long) value)
    {
        nextPossibleRanges.Add(value);
    }

    private static List<(long Low, long High)> CombineRanges(List<(long Low, long High)> nextPossibleRanges)
    {
        var combined = new List<(long Low, long High)>();
        // ranges sorteren zodat je eerder kan stoppen/binary search voor het vinden van relevante mogelijke overlaps
        // overlap kan niet want 2 verschillende acc1 kunnen niet dezelfde acc0 hebben 
        foreach (var r in nextPossibleRanges)
        {
            var newCombined = new List<(long Low, long High)>();
            var oldCombined = new List<(long Low, long High)>();
            (long Low, long High)? merged = null;
            foreach (var c in combined)
            {
                // als r volledig dekt c dan kan c weg
                if (r.Low <= c.Low && r.High >= c.High)
                {
                    newCombined.Add(r);
                    continue;
                }
                // als c volledig dekt r dan kan r weg
                if (c.Low <= r.Low && c.High >= r.High)
                {
                    newCombined.Add(c);
                    continue;
                }
                // als ze overlappen of aansluiten moet je samenvoegen
                var overlap = r.High >= c.Low && r.Low <= c.High;
                var adjacent = r.High + 1 == c.Low || c.High + 1 == r.Low;
                if (overlap || adjacent)
                {
                    var combinedRange = (Low: Math.Min(r.Low, c.Low), High: Math.Max(r.High, c.High));
                    if (merged == null) merged = combinedRange;
                    else
                    {
                        merged = (Math.Min(merged.Value.Low, combinedRange.Low), Math.Max(merged.Value.High, combinedRange.High));
                    }
                    continue;
                }
                oldCombined.Add(c);
            }
            if (merged != null) newCombined.Add(merged.Value);
            if (newCombined.Count == 0) newCombined.Add(r);
            combined = newCombined.Concat(oldCombined).ToList();
        }

        return combined;
    }

    private static (long Low, long High) AddInverse(long value, (long Low, long High) range)
    {
        return (range.Low - value, range.High - value);
    }

    private static (long Low, long High) SubtractInverse(long value, (long Low, long High) range)
    {
        return (value - range.High, value - range.Low);
    }

    [GeneratedRegex("(.*) if acc > (.*)")]
    private static partial Regex GreaterThan();

    [GeneratedRegex("(.*) if acc < (.*)")]
    private static partial Regex LessThan();

    [GeneratedRegex("acc = acc \\+ (.*)")]
    private static partial Regex Add();

    [GeneratedRegex("acc = (.*) - acc")]
    private static partial Regex Subtract();
}