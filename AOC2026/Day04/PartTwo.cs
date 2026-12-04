namespace AOC2026.Day04;

public class PartTwo() : Solution(4)
{
    protected override string Solve(string[] input)
    {
        return PartOne.MinBracketSize(string.Join("", input)).ToString();
    }
}