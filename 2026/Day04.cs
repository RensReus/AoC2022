namespace AoC2026;

class Day04 : BaseDay
{
    [Example(expected: 3, input: "rgbrgbrgbr")]
    [Example(expected: 2, input: "?rv")]
    [Example(expected: 5, input: "o??v???y")]
    [Example(expected: 4, input: "??bg?v??")]
    [Example(expected: 1, input: "??b?????")]
    [Example(expected: 4, input: "??aa?b")]
    [Example(expected: 1, input: "???")]
    [Puzzle(expected: 7835)] // 7062 too low
    public static int Part1(string input)
    {
        var lines = ReadLines(input);
        return lines.Sum(MinInstructionLength);
    }

    private static int MinInstructionLength(string input)
    {
        var length = 1;
        while (true)
        {
            var instruction = input[..length].ToCharArray();
            var valid = true;
            for (int i = 0; i <= input.Length; i += length)
            {
                var part = input.Substring(i, Math.Min(length, input.Length - i));
                for (int j = 0; j < part.Length; j++)
                {
                    if (part[j] != '?' && instruction[j] == '?')
                    {
                        instruction[j] = part[j];
                    }
                    if (part[j] != '?' && instruction[j] != '?' && instruction[j] != part[j])
                    {
                        valid = false;
                    }
                }
            }
            if (valid)
            {
                return length;
            }
            length++;
        }
    }

    [Example(expected: 16, input: "rro??\n?g\n?g???\n??r?????\n??g?\n??\nyy?v?o\n???v\nb?g??\n?y??v?or\n????r?o\n??\n?????\n?r??v?r\n")]
    [Puzzle(expected: 1832)]
    public static int Part2(string input)
    {
        var lines = ReadLines(input);
        var line = lines.Aggregate((a, b) => a + b);
        return MinInstructionLength(line);
    }
}