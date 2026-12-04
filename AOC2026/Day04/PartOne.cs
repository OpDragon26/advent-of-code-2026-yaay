namespace AOC2026.Day04;

public class PartOne() : Solution(4)
{
    protected override string Solve(string[] input)
    {
        return input.Select(MinBracketSize).Sum().ToString();
    }

    public static int MinBracketSize(string pattern)
    {
        for (int size = 1; size < pattern.Length; size++)
            if (BracketSizeValid(pattern, size))
                return size;
        return pattern.Length;
    }

    private static bool BracketSizeValid(string pattern, int size)
    {
        int l = BracketCount(pattern, size);
        
        // for each bracket index
        for (int j = 0; j < size; j++)
        {
            char constraint = '?';
            // for each bracket
            for (int i = 0; i < l; i++)
            {
                int index = i * size + j;
                char current = index >= pattern.Length 
                    ? '?' 
                    : pattern[index];
                if (current == '?' || current == constraint)
                    continue;
                if (constraint == '?')
                    constraint = current;
                if (constraint != current)
                    return false;
            }
        }

        return true;
    }

    private static int BracketCount(string pattern, int bracketSize)
    {
        return pattern.Length / bracketSize + (pattern.Length % bracketSize == 0 ? 0 : 1);
    }
}