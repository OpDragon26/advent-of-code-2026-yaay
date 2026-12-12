namespace AOC2026.Day11;

public class Instruction
{
    private readonly long Value;
    private readonly char Operation;
    private readonly Func<long, bool>? Condition;
    private bool HasCondition => Condition is not null;

    public Instruction(string line)
    {
        string[] part = line.Split(' ');
        Operation = part[3][0];
        Value = long.Parse(Operation == '+' ? part[4] : part[2]);
        if (part.Length > 5)
        {
            // contains condition
            Condition = part[7][0] == '<'
                ? acc => acc < long.Parse(part[8])
                : acc => acc > long.Parse(part[8]);
        }
    }

    public long Execute(long acc)
    {
        if (HasCondition && !Condition!(acc))
            return acc;
        return Operation == '-'
            ? Value - acc
            : Value + acc;
    }

    public IEnumerable<long> Reverse(long acc)
    {
        long origin = Operation == '+'
            ? acc - Value
            : Value - acc;
        if (!HasCondition)
            yield return origin;
        else
        {
            if (Execute(acc) == acc)
                yield return acc;
            if (Execute(origin) == acc)
                yield return origin;
        }
    }
}