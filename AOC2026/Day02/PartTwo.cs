using AOC2026.Lib;

namespace AOC2026.Day02;

public class PartTwo() : Solution<string>(2)
{
    protected override string ParseInput(string[] lines)
    {
        return lines[0];
    }

    protected override string Solve(string input)
    {
        input = Rearrange(input);
        char pos = 'r';
        int distance = 0;
        foreach (char c in input)
        {
            distance += DistanceBetween(pos, c);
            pos = c;
        }

        return distance.ToString();
    }
    
    /* from top to side
     *    r o y g b v
     *  r 6 5 4 3 2 1
     *  o 1 6 5 4 3 2
     *  y 2 1 6 5 4 3
     *  g 3 2 1 6 5 4
     *  b 4 3 2 1 6 5
     *  v 5 4 3 2 1 6
     */
    
    private int DistanceBetween(char from, char to)
    {
        int result = (12 + Index[to] - Index[from]) % 6;
        return result == 0 ? 6 : result;
    }

    private static readonly Dictionary<char, int> Index = new()
    {
        {'r', 0},
        {'o', 1},
        {'y', 2},
        {'g', 3},
        {'b', 4},
        {'v', 5},
    };

    private static string Rearrange(string input)
    {
        Counter<char> counter = new();
        foreach (char c in input)
            counter.AddCount(c);
        return new string('r', counter.GetValueOrDefault('r', 0))
               + new string('v', counter.GetValueOrDefault('v', 0))
               + new string('b', counter.GetValueOrDefault('b', 0))
               + new string('g', counter.GetValueOrDefault('g', 0))
               + new string('y', counter.GetValueOrDefault('y', 0))
               + new string('o', counter.GetValueOrDefault('o', 0));
    }
}