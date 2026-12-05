using AOC2026.Lib;

namespace AOC2026.Day05;

public class PartOne() : Solution(5)
{
    protected override string Solve(string[] input)
    {
        return input
            .Select(Button.Parse)
            .Combinations(3)
            .Select(ApplyAll)
            .DistinctHash()
            .Sum()
            .ToString();
    }

    private static int ApplyAll(IEnumerable<Button> buttons)
    {
        int v = 0;
        foreach (var button in buttons)
            v = button.Apply(v);
        return v;
    }

    protected override string[] ParseInput(string[] lines)
    {
        return lines[0].Split();
    }
}

