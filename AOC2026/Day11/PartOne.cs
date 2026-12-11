namespace AOC2026.Day11;

public class PartOne() : Solution<Instruction[]>(11)
{
    protected override string Solve(Instruction[] input)
    {
        long acc = 2026;
        foreach (var instruction in input)
            acc = instruction.Execute(acc);
        return acc.ToString();
    }

    protected override Instruction[] ParseInput(string[] lines)
    {
        return lines.Select(line => new Instruction(line)).ToArray();
    }
}