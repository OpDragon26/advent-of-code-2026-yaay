namespace AOC2026.Day03;

public class PartOne() : Solution(3)
{
    protected override string Solve(string[] input)
    {
        HashSet<int>[] Grid = GenerateGrid(input);
        
        int count = 0;
        // for each row
        for (int i = 0; i < input.Length; i++)
        {
            HashSet<int> used = new HashSet<int>();
            // for each tree in row
            foreach (var tree in Grid[i])
            {
                used.Add(tree);
                // for each other tree in row
                foreach (int candidate in Grid[i])
                {
                    if (used.Contains(candidate)) // already checked with every other tree
                        continue;
                    if (FoundSquare(Grid, i, tree, candidate))
                        count++;
                }
            }
        }
        
        return count.ToString();
    }

    private static bool FoundSquare(HashSet<int>[] grid, int row, int first, int second)
    {
        int distance = Math.Abs(first - second);
        int targetRow = row + distance;
        if (targetRow >= grid.Length)
            return false;
        return grid[targetRow].Contains(first) && grid[targetRow].Contains(second);
    }

    private static HashSet<int>[] GenerateGrid(string[] input)
    {
        HashSet<int>[] Grid = new HashSet<int>[input.Length];
        for (int i = 0; i < input.Length; i++)
        {
            Grid[i] = new HashSet<int>();
            for (int j = 0; j < input.Length; j++)
                if (input[i][j] == '#')
                    Grid[i].Add(j);
        }

        return Grid;
    }
}