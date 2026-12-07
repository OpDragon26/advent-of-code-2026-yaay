namespace AOC2026.Day07;

public class PartOne() : Solution(7)
{
    protected override string Solve(string[] input)
    {
        Dictionary<string, List<Instruction>> instructions = new();
        foreach (string line in input)
            Instruction.Parse(instructions, line);
        return string.Join('\n', instructions["SHOVEL"].Select(x => x.Follow()).Aggregate((a, b) => a.Concat(b).ToList()));
    }
}