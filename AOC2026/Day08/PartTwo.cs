namespace AOC2026.Day08;

public class PartTwo() : Solution<(string seed, long start, int length)>(8)
{
    protected override string Solve((string seed, long start, int length) input)
    {
        
        List<char> final = new();
        int l = input.seed.Length;
        
        for (long i = input.start - 1; i < input.start + input.length - 1; i++)
            final.Add(FindChar(i, input.seed));
        
        /*
        for (int i = 0; i < 11; i++)
        {
            final.Add(FindChar(i, input.seed));
            Console.WriteLine(BacktraceIndex(i, l));
            //Console.WriteLine();
        }
        */

        return string.Concat(final);
    }

    char FindChar(long i, string seed)
    {
        while (i >= seed.Length)
            i = BacktraceIndex(i, seed.Length);
        return seed[(int)i];
    }
    
    long BacktraceIndex(long i, long l)
    {
        //Console.WriteLine($"Backtrace {i} with l {l}");
        int n = BracketIndex(i, l);
        //Console.WriteLine($"n: {n}");
        (long from, long to) bracket = GetBracket(l, n);
        //Console.WriteLine($"bracket: {bracket.from}-{bracket.to}");
        long localIndex = i - bracket.from;
        //Console.WriteLine($"local: {localIndex}");
        //Console.WriteLine($"result: {2 * (n-1) - localIndex}");
        
        return 2 * (n-1) - localIndex;
    }

private (long from, long to) GetBracket(long l, long n)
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

        start += 100000000000000;
        
        return (seed, start, length);
    }
}