namespace AOC2026.Day11;

public class Instruction
{
    private long Bonus;
    private char Operation;
    private Func<long, bool> Condition;
    private bool HasCondition;

    public Instruction(string line)
    {
        string[] part = line.Split(' ');
        Operation = part[3][0];
        Bonus = long.Parse(Operation == '+' ? part[4] : part[2]);
        HasCondition = part.Length > 5;
        if (HasCondition)
        {
            // contains condition
            Condition = part[7][0] == '<'
                ? acc => acc < long.Parse(part[8])
                : acc => acc > long.Parse(part[8]);
        }
    }

    public long Execute(long acc)
    {
        if (HasCondition && !Condition(acc))
            return acc;
        return Operation == '-'
            ? Bonus - acc
            : Bonus + acc;
    }
}