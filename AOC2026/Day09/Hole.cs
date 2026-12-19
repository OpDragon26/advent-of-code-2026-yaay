using AOC2026.Lib;

namespace AOC2026.Day09;

public class Hole
{
    public readonly HashSet<(int x, int y)> Traces;
    private readonly HashSet<(int x, int y)> Exits;
    
    public Hole(Trace[,] circuit, HashSet<(int x, int y)> traces)
    {
        Traces = traces;
        Exits = new();
        foreach ((int x, int y) trace in Traces)
        foreach ((int x, int y) offset in OrthogonalOffsets)
        {
            (int x, int y) target = trace.Offset(offset);
            // if a neighboring trace connects to this
            if (circuit[target.x, target.y].Offsets.Any(c => c == offset.Apply(x => -x)))
            {
                Exits.Add(trace);
                break;
            }
        }
    }

    public bool InvalidPath(HashSet<(int x, int y)> path)
    {
        // if path is not relevant
        if (!Traces.Any(path.Contains))
            return false;
        
        bool invalid = Exits.Count(x => !path.Contains(x)) == 0 && Traces.Count(x => !path.Contains(x)) != 0;
        if (invalid)
            return true;
        
        HashSet<(int x, int y)> neverVisited = new(Traces.Where(x => !path.Contains(x)));
        
        // go from each exit, try to see how many you can find
        foreach ((int x, int y) exit in Exits)
        {
            if (path.Contains(exit))
                continue;
            HashSet<(int x, int y)> foundExits = new();

            HashSet<(int x, int y)> explored = new();
            HashSet<(int x, int y)> current = [exit];
            HashSet<(int x, int y)> next = new();

            //Console.WriteLine($"hole: {string.Join(' ', Traces)}");
            while (current.Count != 0)
            {
                //Console.WriteLine($"current: {string.Join(' ', current)}");
                // for each trace, if the neighbors are in the hole, add them to the next set of checks
                foreach ((int x, int y) trace in current)
                {
                    neverVisited.Remove(trace);
                    explored.Add(trace);
                    if (Exits.Contains(trace))
                        foundExits.Add(trace);
                    foreach ((int x, int y) offset in OrthogonalOffsets)
                    {
                        (int x, int y) target = trace.Offset(offset);
                        if (Traces.Contains(target) && !explored.Contains(target) && !path.Contains(target))
                            next.Add(target);
                    }
                }
                
                current = next;
                next = new();
            }

            //Console.WriteLine($"{foundExits.Count} from {exit}");
            
            if (foundExits.Count % 2 == 1)
                return true;
        }
        
        if (neverVisited.Count != 0)
            return true;
        
        return false;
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