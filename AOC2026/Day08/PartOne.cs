namespace AOC2026.Day08;

public class PartOne() : Solution<(string seed, int start, int length)>(8)
{
    protected override string Solve((string seed, int start, int length) input)
    {
        string pwString = input.seed;
        int requiredLength = input.start + input.length;

        int n = 1;
        while (pwString.Length < requiredLength)
        {
            pwString += string.Concat(pwString[(n - 1)..(2 * n - 1)].Reverse());
            n++;
            //Console.WriteLine($"step {n} : {pwString}");
        }
        
        return pwString[(input.start - 1)..(input.start + input.length - 1)];
    }

    protected override (string seed, int start, int length) ParseInput(string[] lines)
    {
        string seed = lines[0].Split(':')[1][1..];
        int start = int.Parse(lines[1].Split(':')[1][1..]);
        int length = int.Parse(lines[2].Split(':')[1][1..]);
        
        return (seed, start, length);
    }
}