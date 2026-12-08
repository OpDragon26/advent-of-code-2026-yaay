namespace AOC2026.Day08;

public class PartTwo() : Solution<(string seed, ulong start, uint length)>(8)
{
    protected override string Solve((string seed, ulong start, uint length) input)
    {
        
    }

    private (ulong from, ulong to) GetBracket(uint l, uint n)
    {
        ulong start = (((n * n) - n) / 2) + l;
        return (start, start + n);
    }

    private (ulong from, ulong to) BracketOf(ulong index, uint l)
    {
        if (index < l)
            return (0, l);
    }
    
    protected override (string seed, ulong start, uint length) ParseInput(string[] lines)
    {
        string seed = lines[0].Split(':')[1][1..];
        ulong start = ulong.Parse(lines[1].Split(':')[1][1..]);
        uint length = uint.Parse(lines[2].Split(':')[1][1..]);

        //start += 100000000000000;
        
        return (seed, start, length);
    }
}