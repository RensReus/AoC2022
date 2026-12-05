namespace AoC2026;

class Day05 : BaseDay
{
    private enum ButtonType { Append, Multiply, Divide, Replace, Octal, Backspace }
    private record Button(int? Value1, int? Value2, ButtonType Type);
    [Example(expected: 4268, input: "[9] [*9] [/2] [1->9] [oct] [bksp]")]
    [Puzzle(expected: 19953)]
    public static int Part1(string input)
    {
        var buttons = ReadLines(input).Single().Split(' ').Select(ParseButtons).ToList();
        var outcomes = new HashSet<int> { 0 };
        var next = new HashSet<int> { 0 };
        for (int i = 0; i < 3; i++)
        {
            next = ApplyButtons(next, ref outcomes, buttons, 0);
        }

        return outcomes.Sum();
    }

    private static HashSet<int> ApplyButtons(HashSet<int> next, ref HashSet<int> outcomes, List<Button> buttons, int limit)
    {
        var newNext = new HashSet<int>();
        foreach (var b in buttons)
        {
            foreach (int o in next)
            {
                var newO = ApplyButton(o, b, limit);
                if (outcomes.Contains(newO)) continue;
                newNext.Add(newO);
                outcomes.Add(newO);
            }
        }
        return newNext;
    }

    private static int ApplyButton(int o, Button b, int limit)
    {
        var outcome = b.Type switch
        {
            ButtonType.Append => o * 10 + b.Value1!.Value,
            ButtonType.Multiply => o * b.Value1!.Value,
            ButtonType.Divide => o / b.Value1!.Value,
            ButtonType.Replace => int.Parse(o.ToString().Replace((char)(b.Value1!.Value + '0'), (char)(b.Value2!.Value + '0'))),
            ButtonType.Octal => int.Parse(Convert.ToString(o, 8)),
            ButtonType.Backspace => o / 10,
            _ => throw new Exception()
        };

        return outcome < limit || limit == 0 ? outcome : o;
    }

    private static Button ParseButtons(string line)
    {
        return line switch
        {
            "[oct]" => new Button(null, null, ButtonType.Octal),
            "[bksp]" => new Button(null, null, ButtonType.Backspace),
            _ when line.StartsWith("[*") => new Button(int.Parse(line[2..3]), null, ButtonType.Multiply),
            _ when line.StartsWith("[/") => new Button(int.Parse(line[2..3]), null, ButtonType.Divide),
            _ when line.StartsWith("[") && line.Contains("->") => new Button(int.Parse(line[1..2]), int.Parse(line[4..5]), ButtonType.Replace),
            _ => new Button(int.Parse(line[1..2]), null, ButtonType.Append)
        };
    }

    [Example(expected: 35332647, input: "[9] [*9] [/2] [1->9] [oct] [bksp]")]
    [Puzzle(expected: 39567867)]
    public static int Part2(string input)
    {
        var buttons = ReadLines(input).Single().Split(' ').Select(ParseButtons).ToList();
        var outcomes = new HashSet<int> { 0 };
        var next = new HashSet<int> { 0 };
        while (next.Count > 0)
        {
            next = ApplyButtons(next, ref outcomes, buttons, 10_000);
        }

        return outcomes.Sum();
    }
}