using AOC2026.Lib;

namespace AOC2026.Day09;

public class Solver
{
    private readonly Trace[,] Circuit;
    public readonly Dictionary<(int x, int y), Trace> Taken;
    public readonly HashSet<(int x, int y)> Path;
    private readonly (int x, int y) Start;
    private readonly int BrokenCount;
    private Trace this[int x, int y] => Taken.TryGetValue((x,y), out var t) ? t : Circuit[x, y];
    private Trace this[(int x, int y) current] => this[current.x, current.y];

    private readonly (int x, int y) Current;
    private readonly (int x, int y) Previous;
    public readonly int Depth;
    
    public Solver(Trace[,] circuit, Dictionary<(int x, int y), Trace> taken, HashSet<(int x, int y)> path, (int x, int y) start, (int x, int y) current, (int x, int y) previous, int depth, int brokenCount = -1)
    {
        BrokenCount = brokenCount == -1 ? circuit.Count(t => t.Replacable) : brokenCount;
        Circuit = circuit;
        Taken = new(taken);
        Path = new(path);
        Start = start;
        Current = current;
        Previous = previous;
        Depth = depth;
    }
    
    public bool TrySolve(Queue<Solver> queue)
    {
        if (Current == Start)
        {
            /*
            Print();
            Console.WriteLine(this[Current]);
            Console.WriteLine(Current);
            Console.WriteLine(Previous);
            Console.WriteLine($"{Taken.Count} {BrokenCount}");
            */
            return CheckSolution();
        }

        if (!this[Current].Replacable)
        {
            (int x, int y) next = Current.Offset(this[Current].Offsets.Pick(t => Current.Offset(t) != Previous));
            Solver solver = new Solver(Circuit, Taken, Path, Start, next, Current, Depth + 1, BrokenCount);
            solver.Path.Add(Current);
            queue.Enqueue(solver);
        }
        else
        {
            HashSet<Trace> candidates = FitCheck(Current);
            foreach (Trace candidate in candidates)
            {
                (int x, int y) next = Current.Offset(candidate.Offsets.Pick(t => Current.Offset(t)  != Previous));
                Solver solver = new Solver(Circuit, Taken, Path, Start, next, Current, Depth + 1, BrokenCount);
                solver.Taken.Add(Current, candidate);
                solver.Path.Add(Current);
                queue.Enqueue(solver);
            }
        }

        return false;
    }

    private bool CheckSolution()
    {
        return Taken.Count == BrokenCount;
    }
    
    private HashSet<Trace> FitCheck((int x, int y) current)
    {
        Compat top = this[current.x, current.y - 1].Bottom;
        Compat bottom = this[current.x, current.y + 1].Top;
        Compat right = this[current.x + 1, current.y].Left;
        Compat left = this[current.x - 1, current.y].Right;

        return new(PartOne.Candidates.Where(t => t.FitsTo(bottom, top, left, right)));
    }

    public void Apply()
    {
        foreach (var (target, trace) in Taken)
            Circuit[target.x, target.y] = trace;
    }
    
    protected void Print()
    {
        for (int i = 0; i < Circuit.GetLength(1); i++)
        {
            for (int j = 0; j < Circuit.GetLength(0); j++)
                Console.Write(this[j,i]);
            Console.WriteLine();
        }
    }
}