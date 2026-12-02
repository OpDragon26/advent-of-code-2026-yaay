namespace AOC2026.Day02;

public class PartOne() : Solution<string>(2)
{
    protected override string ParseInput(string[] lines)
    {
        return lines[0];
    }

    protected override string Solve(string input)
    {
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
}