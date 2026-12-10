using AOC2026.Lib;

namespace AOC2026.Day10;

public class PartOne() : Solution<List<List<Area>>>(10)
{
    public static readonly (int x, int y)[] OrthogonalOffsets = [(1,0), (-1,0), (0,1), (0,-1)];
    
    protected override string Solve(List<List<Area>> input)
    {
        ulong total = 1;
        foreach (List<Area> region in input)
        {
            int regionCount = 0;
            foreach (Area area in region)
            {
                int count = MazeSolver<bool>.Solve(
                    area.Map,
                    Directions,
                    (1, 1),
                    solver => solver.Current == area.End
                ).Count - 1;
                //Console.WriteLine(count);
                regionCount += count;
            }

            //Console.WriteLine(regionCount);
            total *= (ulong)regionCount;
        }
        return total.ToString();
    }

    
    private static List<(int x, int y)> Directions(bool[,] grid, (int x, int y) origin)
    {
        List<(int x, int y)> directions = new();
        foreach ((int x, int y) offset in OrthogonalOffsets)
        {
            (int x, int y) target = origin.Offset(offset);
            if (grid[target.x, target.y])
                directions.Add(target);
        }
        return directions;
    }

    protected override List<List<Area>> ParseInput(string[] lines)
    {
        List<List<Area>> areasList = new();
        List<string> region = new();
        foreach (var line in lines)
        {
            if (line.StartsWith("#"))
                region.Add(line);
            else
            {
                areasList.Add(ParseRegion(region));
                region.Clear();
            }
        }
        areasList.Add(ParseRegion(region));
        return areasList;
    }

    private List<Area> ParseRegion(List<string> lines)
    {
        List<Area> region = [];
        for (int i = 0; i < lines[1].Count(c => c == '@'); i++)
            region.Add(new Area(lines, i));
        return region.ToList();
    }
}