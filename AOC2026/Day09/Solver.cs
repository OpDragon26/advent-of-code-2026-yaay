using AOC2026.Lib;

namespace AOC2026.Day09;

public class Solver(Trace[,] circuit, Queue<Solver> searchTree, List<Dictionary<(int x, int y), Trace>> paths, Dictionary<(int x, int y), Trace>? path, 
    (int x, int y) current, (int x, int y) previous)
{
    private readonly Trace[,] Circuit = circuit;
    private readonly List<Dictionary<(int x, int y), Trace>> Paths = paths;
    private readonly Dictionary<(int x, int y), Trace> Path = new(path ?? []);

    private Trace this[int x, int y] => Path.TryGetValue((x, y), out var trace) ? trace : Circuit[x, y];
    
    public void Solve()
    {
        if (!Circuit[current.x, current.y].Replacable)
        {
            Path.Add(current, Circuit[current.x, current.y]);
            Paths.Add(Path);
            return;
        }
        
        HashSet<Trace> candidates = FindAvailable();
        foreach (Trace candidate in candidates)
        {
            (int x, int y) next = candidate.Offsets
                .Apply(c => c.Offset(current))
                .Pick(c => c != previous);
            //Console.WriteLine($"{current} {candidate.Char} => {next}");
            Solver solver = new(Circuit, searchTree, Paths, Path, next, current);
            solver.Path.Add(current, candidate);
            searchTree.Enqueue(solver);
        }
    }
    
    private HashSet<Trace> FindAvailable()
    {
        HashSet<Trace> fits = new();
        
        Compat top = this[current.x, current.y - 1].Bottom;
        Compat bottom = this[current.x, current.y + 1].Top;
        Compat right = this[current.x + 1, current.y].Left;
        Compat left = this[current.x - 1, current.y].Right;

        foreach (var trace in PartOne.Candidates)
            if (trace.FitsTo(bottom, top, left, right))
                fits.Add(trace);

        return fits;
    }
}