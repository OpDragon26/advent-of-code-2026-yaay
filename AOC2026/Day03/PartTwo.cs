using AOC2026.Lib;

namespace AOC2026.Day03;

public class PartTwo() : Solution(3)
{
    protected override string Solve(string[] input)
    {
        HashSet<int>[] Grid = GenerateGrid(input);
        HashSet<(int, int)> Set = GenerateSet(input);

        int count = 0;
        HashSet<(int, int)> Checked = new();
        // for each tree
        foreach ((int y, int x) current in Set)
        {
            Checked.Add(current);
            // for each tree not already checked
            foreach ((int y, int x) candidate in Set)
            {
                if (Checked.Contains(candidate))
                    continue;

                int yOffset = candidate.y - current.y;
                int xOffset = candidate.x - current.x;

                (int y, int x) candidateCornerOffset = (-xOffset, yOffset);
                (int y, int x) corner1 = current.Offset(candidateCornerOffset);
                (int y, int x) corner2 = candidate.Offset(candidateCornerOffset);
                if (HasTreeAt(Grid, corner1) && HasTreeAt(Grid, corner2))
                    count++;
            }
        }
        return (count / 2).ToString();
    }

    private static bool HasTreeAt(HashSet<int>[] grid, (int y, int x) tree)
    {
        return tree.y >= 0 && tree.y < grid.Length && grid[tree.y].Contains(tree.x); 
    }

    private static HashSet<(int, int)> GenerateSet(string[] input)
    {
        HashSet<(int, int)> Set = new();
        
        for (int i = 0; i < input.Length; i++)
            for (int j = 0; j < input.Length; j++)
                if (input[i][j] == '#')
                    Set.Add((i, j));
        
        return Set;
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