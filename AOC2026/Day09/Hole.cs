using AOC2026.Lib;

namespace AOC2026.Day09;

public class Hole
{
    public readonly HashSet<(int x, int y)> Traces;
    private readonly HashSet<(int x, int y)> Exits;
    
    public Hole(Trace[,] circuit, HashSet<(int x, int y)> traces)
    {
        HashSet<(int x, int y)> exits = [];
        Traces = traces;
        foreach ((int x, int y) trace in Traces)
        {
            (int x, int y) target = trace.Offset((0, 1));
            if (!Traces.Contains(target) && circuit[target.x, target.y].Top == Compat.Open)
                exits.Add(target);

            target = trace.Offset((0, -1));
            if (!Traces.Contains(target) && circuit[target.x, target.y].Bottom == Compat.Open)
                exits.Add(target);
            
            target = trace.Offset((-1, 0));
            if (!Traces.Contains(target) && circuit[target.x, target.y].Right == Compat.Open)
                exits.Add(target);
            
            target = trace.Offset((1, 0));
            if (!Traces.Contains(target) && circuit[target.x, target.y].Left == Compat.Open)
                exits.Add(target);
        }
        Traces.AddRange(exits);
        Exits = exits;
    }

    public bool ValidatePath(HashSet<(int x, int y)> path)
    {
        return !(Exits.Count(x => !path.Contains(x)) == 0 && Traces.Count(x => !path.Contains(x)) != 0);
    }

    public override string ToString()
    {
        return string.Join(' ', Traces);
    }

    private static readonly (int x, int y)[] OrthogonalOffsets =
    [
        (0, 1),
        (0, -1),
        (-1, 0),
        (1, 0),
    ];
}