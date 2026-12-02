namespace AoC2025;

class ButtonGroup : IEquatable<ButtonGroup>
{
    public List<int[]> Buttons { get; }

    public ButtonGroup(List<int[]> buttons)
    {
        Buttons = buttons;
    }

    public bool Equals(ButtonGroup? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        if (Buttons.Count != other.Buttons.Count) return false;

        for (int i = 0; i < Buttons.Count; i++)
        {
            if (!Buttons[i].SequenceEqual(other.Buttons[i]))
                return false;
        }
        return true;
    }

    public override bool Equals(object? obj) => Equals(obj as ButtonGroup);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var button in Buttons)
        {
            foreach (var value in button)
            {
                hash.Add(value);
            }
        }
        return hash.ToHashCode();
    }
}

class Day10Old : BaseDay
{
    // [Example(expected: 33, input: "[.##.] (3) (1,3) (2) (2,3) (0,2) (0,1) {3,5,4,7}\n[...#.] (0,2,3,4) (2,3) (0,4) (0,1,2) (1,2,3,4) {7,5,12,7,2}\n[.###.#] (0,1,2,3,4) (0,3,4) (0,1,2,4,5) (1,2) {10,11,11,5,10,5}")]
    // [Example(expected: 10, input: "[.##.] (3) (1,3) (2) (2,3) (0,2) (0,1) {3,5,4,7}")]
    // // [Puzzle(expected: 491)]
    // // public static int Part1(string input)
    // // {
    // //     return ReadLines(input).Select(ParseLine).Sum(SolvePart1);
    // // }

    // // private static int SolvePart1((int, List<int>, List<decimal>) tuple)
    // // {
    // //     var (target, buttons, _) = tuple;
    // //     var prevAttemps = new HashSet<int> { 0 };
    // //     for (int i = 0; i < buttons.Count; i++)
    // //     {
    // //         var attempts = new HashSet<int>();
    // //         foreach (var button in buttons)
    // //         {
    // //             foreach (var attempt in prevAttemps)
    // //             {
    // //                 // wel checken dat ik dezelfdde niet nog een keer doe (boeit alleen voor speed)
    // //                 var newAttempt = attempt ^ button;
    // //                 if (newAttempt == target)
    // //                 {
    // //                     return i + 1;
    // //                 }
    // //                 attempts.Add(newAttempt);
    // //             }
    // //         }
    // //         prevAttemps = attempts;
    // //     }

    // //     return int.MinValue;
    // // }

    // // private static (int, List<int>, List<decimal>) ParseLine(string line)
    // // {
    // //     var groups = Regex.Match(line, @"\[(.*)\] (.*) {(.*)}").Groups;
    // //     var targetString = groups[1].Value;
    // //     var target = 0;
    // //     for (int i = 0; i < targetString.Length; i++)
    // //     {
    // //         if (targetString[i] == '#')
    // //         {
    // //             target += 1 << i;
    // //         }
    // //     }
    // //     var buttons = groups[2].Value.Split().Select(ParseButton);
    // //     // var jolt = groups[3].Value;

    // //     return (target, [.. buttons], []);
    // // }

    // // private static int ParseButton(string line)
    // // {
    // //     var groups = line[1..^1].Split(',').Select(int.Parse).ToArray();
    // //     return groups.Sum(b => 1 << b);
    // // }

    // [Example(expected: 33, input: "[.##.] (3) (1,3) (2) (2,3) (0,2) (0,1) {3,5,4,7}\n[...#.] (0,2,3,4) (2,3) (0,4) (0,1,2) (1,2,3,4) {7,5,12,7,2}\n[.###.#] (0,1,2,3,4) (0,3,4) (0,1,2,4,5) (1,2) {10,11,11,5,10,5}")]
    // // [Example(expected: 11, input: "[.##.] (0,1,2,3,4) (0,3,4) (0,1,2,4,5) (1,2) {10,11,11,5,10,5}")]
    // [Example(expected: 44, input: "[#...##] (0,1,3,4,5) (0,4,5) (1,2,3,4) (0,1,2) {132,30,23,13,121,115}")]
    [Example(expected: 77777777, input: "[##..#.##..] (0,1,2,4,5,6,8,9) (3,5,6,7,8) (0,1,2,6,7,8,9) (2,8) (4,6,7,9) (0,1,2,5,6,8,9) (0,1,4,7,8,9) (2,4,5) (0,1,2,3,4,6,7,8) (1,2,4,5,6,9) {60,69,66,12,74,41,76,59,77,81}")]
    [Puzzle(expected: 1111111)]
    public static int Part2(string input)
    {
        var lines = ReadLines(input).ToList();

        var ans = 0;
        var answers = new List<(Dictionary<int[], int>, string)>();
        var tooLong = new List<string>();
        var validCount = 0;
        var total = 1000;

        // foreach (var line in lines.Skip(7).Take(1))
        foreach (var line in lines.Take(total))
        {
            var tuple = ParseLine2(line);
            var solution = new Dictionary<int[], int>();
            var depth = 0;

            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(1));
            try
            {
                var (presses, nestedSolution) = SolvePart2(tuple.Item1, tuple.Item2, [], depth, solution, cts.Token);
                ans += presses;
                answers.Add((nestedSolution, line));
            }
            catch (OperationCanceledException)
            {
                tooLong.Add(line);
            }
        }
        Console.WriteLine("\nFinal solutions:");
        foreach (var solution in answers)
        {
            Console.WriteLine("Puzzle: " + solution.Item2);
            var isValid = CheckSolution(solution.Item1, ParseLine2(solution.Item2).Item2);
            if (isValid) validCount++;
            foreach (var (button, times) in solution.Item1)
            {
                Console.WriteLine($"Button ({string.Join(",", button)}) pressed {times} times");
            }
            Console.WriteLine();
        }
        Console.WriteLine($"Too long puzzles: {tooLong.Count} Valid solutions: {validCount} Invalid solutions: {total - validCount} ");

        return ans;
    }

    private static bool CheckSolution(Dictionary<int[], int> item1, int[] item2)
    {
        if (IsValidSolution(item1, item2))
        {
            Console.WriteLine("Solution is valid!");
            return true;
        }
        else
        {
            Console.WriteLine("Solution is INVALID!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
            // Console.WriteLine($"Expected: [{string.Join(", ", item2)}], got: [{string.Join(", ", "checkTargets")}]");
            return false;
        }
    }

    private static bool IsValidSolution(Dictionary<int[], int> item1, int[] item2)
    {
        var checkTargets = new int[item2.Length];
        foreach (var (button, times) in item1)
        {
            foreach (var index in button)
            {
                checkTargets[index] += times;
            }
        }
        return checkTargets.SequenceEqual(item2);
    }

    private static (int, Dictionary<int[], int>) SolvePart2(List<int[]> buttons, int[] targets, HashSet<(ButtonGroup buttonGroup, int times)> restrictions, int depth, Dictionary<int[], int> solution, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        // if (depth > 1)
        // {
        //     Console.WriteLine("Max depth reached");
        //     return (-1, []);
        // }
        var presses = 0;
        // Console.WriteLine("\n\nAnalyzing restrictions at depth " + depth);
        // LogState(buttons, targets, restrictions, presses, "Initial state");
        (buttons, targets, restrictions, var extraPresses, solution) = SolveZoVerMogelijk(buttons, targets, restrictions, solution);
        if (buttons.Count == 0) // Done
        {
            return (presses, solution);
        }
        // LogState(buttons, targets, restrictions, presses, "Solve zo ver mogelijk");
        // return (-1, []);
        if (extraPresses == -1) // Not possible
        {
            return (-1, []);
        }

        presses += extraPresses;
        // (buttons, targets, restrictions, presses) = FindRanges(buttons, targets, presses);



        var best = int.MaxValue;
        var bestSolution = new Dictionary<int[], int>(solution);
        var buttonsWithMaximum = GetButtonsWithRange(buttons, restrictions).OrderByDescending(b => b.indices.Length).ToList();

        var buttonGuess = buttonsWithMaximum[0];

        for (int pressGuess = buttonGuess.maximum; pressGuess >= 0; pressGuess--)
        {
            var solutionGuess = new Dictionary<int[], int>(solution);
            UpdateSolution(solutionGuess, buttonGuess.indices, pressGuess);
            if (presses + pressGuess >= best) // Dit kan nooit?
            {
                continue;
            }

            // Update states based on guess
            var updatedRestrictions = new HashSet<(ButtonGroup buttonGroup, int times)>();
            foreach (var restriction in restrictions)
            {
                var times = restriction.times;
                var reducedButtongroup = restriction.buttonGroup;
                if (restriction.buttonGroup.Buttons.Any(b => b.SequenceEqual(buttonGuess.indices)))
                {
                    times -= pressGuess;
                    reducedButtongroup = new ButtonGroup(reducedButtongroup.Buttons.Where(b => !b.SequenceEqual(buttonGuess.indices)).ToList());
                }
                updatedRestrictions.Add((reducedButtongroup, times));
            }

            var updatedTargets = (int[])targets.Clone();
            foreach (var index in buttonGuess.indices)
            {
                updatedTargets[index] -= pressGuess;
            }
            if (updatedTargets.Any(t => t < 0))
            {
                continue;
            }

            // LogState(buttons, targets, updatedRestrictions, presses + pressGuess, $"After guessing button ({string.Join(",", buttonGuess.indices)}) pressed {pressGuess} times");

            var updatedButtons = buttons.Where(b => !b.SequenceEqual(buttonGuess.indices)).ToList();
            var (nestedPresses, nestedSolution) = SolvePart2(updatedButtons, updatedTargets, updatedRestrictions, depth + 1, solutionGuess, cancellationToken);
            if (nestedPresses != -1 && presses + pressGuess + nestedPresses < best && updatedTargets.All(t => t == 0))
            {
                best = presses + pressGuess + nestedPresses;
                bestSolution = new Dictionary<int[], int>(nestedSolution);
            }
        }

        return best == int.MaxValue ? (-1, []) : (best, bestSolution);
    }

    private static List<(int[] indices, int minimum, int maximum)> GetButtonsWithRange(List<int[]> buttons, HashSet<(ButtonGroup buttonGroup, int times)> restrictions)
    {
        var buttonsWithRange = new List<(int[] indices, int minimum, int maximum)>();
        foreach (var button in buttons)
        {
            var maximum = restrictions.Where(r => r.buttonGroup.Buttons.Any(b => b.SequenceEqual(button))).Min(r => r.times);
            buttonsWithRange.Add((button, 0, maximum));
        }

        // ga minimum bepalen


        return buttonsWithRange;
    }

    private static HashSet<(ButtonGroup buttonGroup, int times)> FilterRestrictions(HashSet<(ButtonGroup buttonGroup, int times)> restrictions)
    {
        // Console.WriteLine($"\nFiltering {restrictions.Count} restrictions...");
        // LogRestrictions(restrictions);
        var filtered = new HashSet<(ButtonGroup buttonGroup, int times)>();
        foreach (var restriction in restrictions)
        {
            var buttonsA = restriction.buttonGroup.Buttons;
            var overbodig = false;
            foreach (var otherRestriction in restrictions)
            {
                var buttonsB = otherRestriction.buttonGroup.Buttons;
                if (restriction == otherRestriction) continue;
                // als restriction een superset is van otherRestriction dan weet ik dat ik een restriction - other ook al heb dus is de grotere overbodig want er komt niks 
                if (buttonsB.All(bb => buttonsA.Any(ba => ba.SequenceEqual(bb))))
                {
                    overbodig = true;
                    break;
                }
            }
            if (!overbodig)
            {
                filtered.Add(restriction);
            }
        }
        // Console.WriteLine($"\n outcome {filtered.Count} filtered...");
        // LogRestrictions(filtered);
        return filtered;
    }

    private static void LogRestrictions(HashSet<(ButtonGroup buttonGroup, int times)> restrictions)
    {
        foreach (var restriction in restrictions)
        {
            Console.WriteLine($"  {restriction.times} = {string.Join(" + ", restriction.buttonGroup.Buttons.Select(b => $"({string.Join(",", b)})"))}");
        }
    }

    private static (List<int[]> buttons, int[] targets, HashSet<(ButtonGroup button, int times)> restrictions, int presses, Dictionary<int[], int> solution)
        SolveZoVerMogelijk(List<int[]> buttons, int[] targets, HashSet<(ButtonGroup buttonGroup, int times)> restrictions, Dictionary<int[], int> solution)
    {
        var updated = true;
        var count = 0;
        var presses = 0;
        // restrictions = [];
        var prevRestrictions = new HashSet<(ButtonGroup buttonGroup, int times)>(restrictions);
        while (updated && buttons.Count > 0 && count < 20)
        {
            count++;
            updated = false;
            // bepaal restricties op basis van targets en buttons
            foreach (var (target, index) in targets.Select((value, index) => (value, index)))
            {
                if (target == 0)
                {
                    buttons.RemoveAll(button => button.Contains(index));
                }
                var matchingButtons = buttons.Where(button => button.Contains(index)).ToList();
                if (matchingButtons.Count == 0) continue;
                restrictions.Add((new ButtonGroup(matchingButtons), target));
            }
            // LogState(buttons, targets, restrictions, presses, "added restrictions based on targets");


            if (InvalidRestrictions(restrictions))
            {
                // LogState(buttons, targets, restrictions, presses, "Invalid restrictions detected!!!!!!!!!!!!!!!");
                return (new List<int[]>(), targets, restrictions, -1, solution);
            }

            // Console.WriteLine("\n Na controleren van targets (en verwijderen onklikbare buttons):");
            // LogState(buttons, targets, restrictions, presses);

            // remove single button restrictions
            foreach (var solidRestriction in restrictions.Where(r => r.buttonGroup.Buttons.Count == 1).ToList())
            {
                UpdateSolution(solution, solidRestriction.buttonGroup.Buttons[0], solidRestriction.times);
                updated = true;
                var buttonToRemove = solidRestriction.buttonGroup.Buttons[0];
                buttons.Remove(buttonToRemove);
                var timesToApply = solidRestriction.times;
                presses += timesToApply;
                foreach (var index in buttonToRemove)
                {
                    targets[index] -= timesToApply;
                }
                if (targets.Any(t => t < 0))
                {
                    // LogState(buttons, targets, restrictions, presses, "Invalid targets detected after removing single button restriction!!!!!!!!!!!!!!!");
                    return (new List<int[]>(), targets, restrictions, -1, solution);
                }
                var newRestrictions = new HashSet<(ButtonGroup button, int times)>();
                foreach (var r in restrictions)
                {
                    if (r == solidRestriction) continue;
                    var newButton = r.buttonGroup.Buttons.Where(b => b != buttonToRemove).ToList();
                    var newTimes = r.times;
                    if (r.buttonGroup.Buttons.Contains(buttonToRemove))
                    {
                        newTimes -= timesToApply;
                    }
                    if (newButton.Count != 0)
                    {
                        newRestrictions.Add((new ButtonGroup(newButton), newTimes));
                    }
                }
                // LogState(buttons, targets, restrictions, presses, "applied single button restriction: " + string.Join(",", buttonToRemove) + " times: " + timesToApply);

                restrictions = newRestrictions;
            }
            // Console.WriteLine("\n Na verwijderen van single button/ nullen restrictions:");
            // LogState(buttons, targets, restrictions, presses);


            // voor iedere restriction kijk of alle entries voorkomen in een andere restriction
            // zo ja dan kan ik een extra restrictie toevoegen
            var extraRestrictions = new HashSet<(ButtonGroup button, int times)>();
            var extraCount = -1;
            // TODO ook grotere bouwen?
            while (extraCount != extraRestrictions.Count)
            {
                // als hier een negatieve uitkomt dan return invalid
                var combinedRestrictions = new HashSet<(ButtonGroup buttonGroup, int times)>(restrictions);
                combinedRestrictions.UnionWith(extraRestrictions);
                if (InvalidRestrictions(combinedRestrictions))
                {
                    // LogState(buttons, targets, restrictions, presses, "Invalid restrictions detected while adding extra restrictions!!!!!!!!!!!!!!!");
                    return (new List<int[]>(), targets, restrictions, -1, solution);
                }
                extraCount = extraRestrictions.Count;
                foreach (var restriction1 in combinedRestrictions)
                {
                    foreach (var restriction2 in combinedRestrictions)
                    {
                        if (restriction1 == restriction2) continue;
                        // if all buttons in restriction1 are also in restriction2, dan maak een nieuwe restriction met de overgebleven buttons en het verschil in times
                        if (restriction1.buttonGroup.Buttons.All(b1 => restriction2.buttonGroup.Buttons.Any(b2 => b2.SequenceEqual(b1))))
                        {
                            var newButtons = restriction2.buttonGroup.Buttons.Where(b => !restriction1.buttonGroup.Buttons.Any(b1 => b1.SequenceEqual(b))).ToList();
                            var newTimes = restriction2.times - restriction1.times;
                            extraRestrictions.Add((new ButtonGroup(newButtons), newTimes));
                        }
                    }
                }
            }
            restrictions.UnionWith(extraRestrictions);
            restrictions = FilterRestrictions(restrictions);

            if (!restrictions.SetEquals(prevRestrictions))
            {
                updated = true;
                prevRestrictions = [.. restrictions];
            }

            // if (count > 10)
            // {
            //     Console.WriteLine("Too many iterations in adding extra restrictions");
            //     Console.WriteLine($"\n AAAAACount: {count}, found extra restrictions to add:");
            //     LogRestrictions(extraRestrictions);
            //     Console.WriteLine("Existing restrictions:");
            //     LogRestrictions(restrictions);
            //     Console.WriteLine("\n Na Filter:");
            //     LogState(buttons, targets, restrictions, presses);
            // }

            // if (!extraRestrictions.IsSubsetOf(restrictions))
            // {
            //     count++;
            //     // Console.WriteLine($"\n AAAAACount: {count}, found extra restrictions to add:");
            //     // LogRestrictions(extraRestrictions);
            //     // Console.WriteLine("Existing restrictions:");
            //     // LogRestrictions(restrictions);
            //     updated = true;
            // }


            // Console.WriteLine("\n Na Filter:");
            // LogState(buttons, targets, restrictions, presses);

        }
        // LogState(buttons, targets, restrictions, presses);
        return (buttons, targets, restrictions, presses, solution);
    }

    private static void UpdateSolution(Dictionary<int[], int> solution, int[] ints, int times)
    {
        if (solution.ContainsKey(ints))
        {
            solution[ints] += times;
        }
        else
        {
            solution[ints] = times;
        }
    }

    private static bool InvalidRestrictions(HashSet<(ButtonGroup buttonGroup, int times)> restrictions)
    {
        foreach (var (buttonGroup, times) in restrictions)
        {
            if (times < 0)
            {
                return true;
            }

            if (restrictions.Count(r => r.buttonGroup.Equals(buttonGroup)) > 1)
            {
                var same = restrictions.Where(r => r.buttonGroup.Equals(buttonGroup)).ToList();
                return true;
            }
        }
        return false;
    }

    private static void LogState(List<int[]> buttons, int[] targets, HashSet<(ButtonGroup button, int times)> restrictions, int presses, string note = "")
    {
        Console.WriteLine($"\n{note}:");
        Console.WriteLine($"Presses: {presses}, Button count: {buttons.Count} Buttons: {string.Join(", ", buttons.Select(b => $"({string.Join(",", b)})"))} Targets: [{string.Join(", ", targets)}]");
        foreach (var (button, times) in restrictions)
        {
            Console.WriteLine($"{times} = {string.Join(" + ", button.Buttons.Select(b => $"({string.Join(",", b)})"))}");
        }
    }

    private static (List<int[]>, int[]) ParseLine2(string line)
    {
        var groups = Regex.Match(line, @"\[(.*)\] (.*) {(.*)}").Groups;

        var buttons = groups[2].Value.Split().Select(button =>
        {
            var g = button[1..^1].Split(',').Select(int.Parse).ToArray();
            return g;
        }).ToList();
        var targets = groups[3].Value.Split(',').Select(int.Parse).ToArray();

        return (buttons, targets);
    }
}