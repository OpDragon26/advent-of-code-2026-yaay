namespace AOC2026.Day08;

public class PartTwo() : Solution<(string seed, ulong start, uint length)>(8)
{
    protected override string Solve((string seed, ulong start, uint length) input)
    {
        List<(ulong from, ulong to)> Brackets = [(0UL,(ulong)input.seed.Length)]; // (incl,excl)
        ulong n = 1;
        while (Brackets[^1].to < input.start + input.length)
        {
            //Console.WriteLine(Brackets[^1]);
            ulong end = Brackets[^1].to;
            Brackets.Add((end, end + n));
            n++;
        }

        Console.WriteLine(Brackets.Count);

        return "";
    }
    
    protected override (string seed, ulong start, uint length) ParseInput(string[] lines)
    {
        string seed = lines[0].Split(':')[1][1..];
        ulong start = ulong.Parse(lines[1].Split(':')[1][1..]);
        uint length = uint.Parse(lines[2].Split(':')[1][1..]);

        start += 100000000000000;
        
        return (seed, start, length);
    }
}