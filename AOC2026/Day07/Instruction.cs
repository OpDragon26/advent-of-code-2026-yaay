using AOC2026.Lib;

namespace AOC2026.Day07;

public abstract class Instruction(Dictionary<string, List<Instruction>> instructions)
{
    protected readonly Dictionary<string, List<Instruction>> Instructions = instructions;
    public abstract List<(int x, int y)> Follow();
    
    public static void Parse(Dictionary<string, List<Instruction>> instructions, string instruction)
    {
        string[] parts = instruction.Split();
        string key = parts[0];
        instructions.TryAdd(key, new List<Instruction>());
        if (parts[2] == "at") // absolute
        {
            instructions[key].Add(new AbsoluteInstruction(instructions, Utils.ParseCoordinate(parts[3])));
            return;
        }
        if (parts[2] == "between")
        {
            instructions[key].Add(new BetweenInstruction(instructions, parts[3], parts[5]));
            return;
        }

        if (parts[3] == "from")
        {
            (int x, int y) offset = Utils.ParseCoordinate(parts[2]);
            instructions[key].Add(new RelativeInstruction(instructions, offset, parts[4]));
        }
    }
}

public class AbsoluteInstruction(
    Dictionary<string, List<Instruction>> instructions,
    (int x, int y) target) : Instruction(instructions)
{
    public override List<(int x, int y)> Follow()
    {
        return [target];
    }
}

public class RelativeInstruction(
    Dictionary<string, List<Instruction>> instructions, 
    (int x, int y) offset, string source) : Instruction(instructions)
{
    public override List<(int x, int y)> Follow()
    {
        return Instructions[source]
            .Select(x => x.Follow().Select(y => y.Offset(offset)))
            .Aggregate((a, b) => a.Concat(b))
            .ToList();
    }
}

public class BetweenInstruction(
    Dictionary<string, List<Instruction>> instructions,
    string sourceOne, string sourceTwo) : Instruction(instructions)
{
    public override List<(int x, int y)> Follow()
    {
        List<(int x, int y)> coordinates = new();
        foreach ((int x, int y) first in Instructions[sourceOne].Select(x => x.Follow()).Aggregate((a, b) => a.Concat(b).ToList()))
        foreach ((int x, int y) second in Instructions[sourceTwo].Select(x => x.Follow()).Aggregate((a, b) => a.Concat(b).ToList()))
            coordinates.Add(first.Offset(second).Apply(x => x/2));
        
        return coordinates;
    }
}