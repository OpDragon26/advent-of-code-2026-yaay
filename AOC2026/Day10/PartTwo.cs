using AOC2026.Lib;

namespace AOC2026.Day10;

public class PartTwo : PartOne
{
    protected override string Solve(List<List<Area>> input)
    {
        return input
            .Select(Solve)
            .Aggregate((a, b) => a * b)
            .ToString();
    }

    private int Solve(List<Area> region)
    {
        RobotPositions startingPoint = new RobotPositions(region.Count, (1,1));
        HashSet<RobotPositions> found = [startingPoint];
        List<HashSet<RobotPositions>> tree = [[startingPoint]];
        
        int depth = 0;
        while (true)
        {
            depth++;
            tree.Add(new());
            
            foreach (var positions in tree[depth - 1])
            foreach ((int x, int y) offset in OrthogonalOffsets)
            {
                RobotPositions neighbours = new RobotPositions(positions, offset);
                if (CanMoveTo(region, neighbours))
                {
                    RobotPositions offsetPositions = OffsetIfPossible(region, positions, offset);
                    if (found.Contains(offsetPositions) || !BenefitsAny(region, offsetPositions, positions))
                        continue;
                    found.Add(offsetPositions);
                    tree[depth].Add(offsetPositions);
                }
            }

            Console.WriteLine($"{depth}: {tree[depth].Count}");
            
            if (tree[depth].Any(pos => pos.Positions.All(x => x.Equals(region[0].End))))
            {
                Console.WriteLine($"Found: {depth}");
                return depth;
            }
        }
    }

    private bool BenefitsAny(List<Area> region, RobotPositions positions, RobotPositions originPositions)
    {
        for (int i = 0; i < region.Count; i++)
        {
            var target = positions.Positions[i];
            var origin = originPositions.Positions[i];
            if (region[i].Distance[target.x, target.y] < region[i].Distance[origin.x, origin.y])
                return true;
        }
        return false;
    }
    
    private bool CanMoveTo(List<Area> region, RobotPositions positions)
    {
        for (int i = 0; i < region.Count; i++)
            if (region[i][positions.Positions[i]])
                return true;
        return false;
    }

    private RobotPositions OffsetIfPossible(
        List<Area> region, 
        RobotPositions positions, 
        (int x, int y) offset)
    {
        (int x, int y)[] offsetPositions = new (int x, int y)[region.Count];
        for (int i = 0; i < region.Count; i++)
        {
            (int x, int y) target = positions.Positions[i].Offset(offset);
            offsetPositions[i] = region[i][target]
                ? target
                : positions.Positions[i];
        }
        return new RobotPositions(offsetPositions);
    }
}