using AOC2026.Lib;

namespace AOC2026.Day09;

public class PartTwo : PartOne
{
    protected override string Solve(Trace[,] input)
    {
        FillCircuitBoardPartial(input);
        //Print(input);
        
        List<Hole> holes = GenerateHoles(input);
        //Console.WriteLine(string.Join('\n', holes));
        
        (int x, int y) start = FindStartingCoordinates(input); // start is always F
        (int x, int y) current = start.Offset((1, 0));

        Queue<Solver> searchTree = new();
        searchTree.Enqueue(new(input, new(), new(), start, current, start, 0));
        int depth = 0;
        int nodes = 0;
        while (true)
        {
            nodes++;
            Solver branch =  searchTree.Dequeue();
            if (branch.Depth > depth)
            {
                depth = branch.Depth;
                Console.WriteLine($"Depth: {depth} Nodes: {nodes}");
                nodes = 0;

                if (depth % 10 == 0)
                {
                    Queue<Solver> newSearchTree = new();
                    foreach (Solver solver in searchTree)
                    {
                        bool valid = true;
                        foreach (Hole hole in holes)
                            if (!hole.ValidatePath(solver.Path))
                            {
                                valid = false;
                                break;
                            }
                        if (valid)
                            newSearchTree.Enqueue(solver);
                    }
                    
                    searchTree = newSearchTree;
                }
            }
                
            if (branch.TrySolve(searchTree))
            {
                branch.Apply();
                break;
            }
        }
        
        return Sum(input).ToString();
    }

    private static (int x, int y) FindStartingCoordinates(Trace[,] circuit)
    {
        for (int i = 1; i < circuit.GetLength(0)-1; i++)
        for (int j = 1; j < circuit.GetLength(1)-1; j++)
            if (circuit[i, j].Char != '#')
                return (i, j);
        throw new Exception("???");
    }

    private static void FillHole(Trace[,] circuit, Hole hole, Solver filler)
    {
        foreach ((int x, int y) trace in hole.Traces)
            if (filler.Taken.TryGetValue(trace, out var t))
                circuit[trace.x, trace.y] = t;
    }

    private static List<Hole> GenerateHoles(Trace[,] circuit)
    {
        int groupNumber = 1;
        int[,] numbered = new int[circuit.GetLength(0), circuit.GetLength(1)];
        for (int i = 1; i < circuit.GetLength(0)-1; i++)
        for (int j = 1; j < circuit.GetLength(1)-1; j++)
        {
            if (!circuit[i, j].Replacable)
                continue;

            if (circuit[i - 1, j].Replacable)
            {
                if (circuit[i, j - 1].Replacable)
                {
                    if (numbered[i - 1, j] == numbered[i, j - 1])
                        numbered[i, j] = numbered[i, j - 1];
                    else
                    {
                        numbered[i, j] = numbered[i, j - 1];
                        numbered.Replace(numbered[i - 1, j], numbered[i, j - 1]);
                    }
                }
                else
                    numbered[i, j] = numbered[i - 1, j];
            }
            else
                numbered[i, j] = groupNumber++;
        }

        Dictionary<int, HashSet<(int x, int y)>> holes = new();
        for (int i = 1; i < circuit.GetLength(0)-1; i++)
        for (int j = 1; j < circuit.GetLength(1) - 1; j++)
            if (numbered[i, j] != 0)
            {
                holes.TryAdd(numbered[i, j], new());
                holes[numbered[i,j]].Add((i, j));
            }
        return holes.Values.Select(x => new Hole(circuit, x)).ToList();
    }
}