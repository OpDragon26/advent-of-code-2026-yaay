namespace AOC2026.Day08;

public class PartTwo() : Solution<(string seed, long start, int length)>(8)
{
    protected override string Solve((string seed, long start, int length) input)
    {
        int l = input.seed.Length;
        for (long i = 0; i < 50; i++)
        {
            Console.WriteLine($"{i} {BracketIndex(i, l)} {GetBracket(l,BracketIndex(i, l))}");
        }

        return "";
    }

    private (long from, long to) GetBracket(int l, int n)
    {
        if (n == 0)
            return (0, l);
        long start = (((n * n) - n) / 2) + l;
        return (start, start + n);
    }

    private int BracketIndex(long index, long l)
    {
        if (index < l)
            return 0;
        double d = 1 - 8 * l + 8 * index;
        double dResult = Math.Sqrt(d);
        int final = (int)(1 + dResult) / 2;
        return final;
    }
    
    protected override (string seed, long start, int length) ParseInput(string[] lines)
    {
        string seed = lines[0].Split(':')[1][1..];
        long start = long.Parse(lines[1].Split(':')[1][1..]);
        int length = int.Parse(lines[2].Split(':')[1][1..]);

        //start += 100000000000000;
        
        return (seed, start, length);
    }
}