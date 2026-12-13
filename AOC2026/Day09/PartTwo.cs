using AOC2026.Lib;

namespace AOC2026.Day09;

public class PartTwo : PartOne
{
    protected override string Solve(Trace[,] input)
    {
        FillCircuitBoardPartial(input);
        //Print(input);
        
        HashSet<(int x, int y)> exitPoints = FindExitPoints(input);
        Dictionary<(int x, int y), (int x, int y)> connections = FindExistingConnections(input, exitPoints);
                Console.WriteLine(input.Count(x => x.Replacable));
        

        while (input.Contains(trace => trace.Replacable))
        {
            //Print(input);

            Dictionary<(int x, int y), Trace>? solution = null;
            
            foreach ((int x, int y) exit in exitPoints)
            {
                (int x, int y) neighbour = input[exit.x, exit.y].Offsets
                    .Apply(x => exit.Offset(x))
                    .Pick(x => input[x.x, x.y].Replacable);
                
                List<Dictionary<(int x, int y), Trace>> solutions = new();
                Queue<Solver> searchTree = new();
                searchTree.Enqueue(new Solver(input, searchTree, solutions, null, neighbour, exit));
                while (searchTree.Count > 0)
                {
                    Solver solver = searchTree.Dequeue();
                    solver.Solve();
                }

                //Console.WriteLine($"Exit: {exit}");
                //Console.WriteLine($"Solutions:\n{string.Join('\n', solutions.Select(path => string.Join(' ', path.Select(x => x.Key))))}");
                solutions.RemoveAll(x => x.ContainsKey(connections[exit]));
                //Console.WriteLine($"Solutions after filter:\n{string.Join('\n', solutions.Select(path => string.Join(' ', path.Select(x => x.Key))))}");
                
                if (solutions.Count == 1)
                {
                    solution = solutions[0];
                    break;
                }
            }

            if (solution is null)
            {
                Print(input);
                Console.WriteLine(input.Count(x => x.Replacable));
                throw new Exception("No solution found");
            }
            Apply(input, solution);
            FillCircuitBoardPartial(input);
            exitPoints = FindExitPoints(input);
            connections = FindExistingConnections(input, exitPoints);
        }
        
        return Sum(input).ToString();
    }

    private static void Apply(
        Trace[,] circuit,
        Dictionary<(int x, int y), Trace> solution)
    {
        foreach (KeyValuePair<(int x, int y), Trace> trace in solution)
            circuit[trace.Key.x, trace.Key.y] = trace.Value;
    }
    
    private static HashSet<(int x, int y)> FindExitPoints(Trace[,] circuit)
    {
        HashSet<(int x, int y)> exitPoints = new();
        
        for (int x = 1; x < circuit.GetLength(0)-1; x++)
        for (int y = 1; y < circuit.GetLength(1) - 1; y++)
        {
            (int x, int y) source = (x, y);
            if (!circuit[x,y].Replacable && circuit[x, y].Offsets
                .Apply(offset => source.Offset(offset))
                .Any(a => circuit[a.x, a.y].Replacable))
                exitPoints.Add(source);
        }
            
        return exitPoints;
    }

    private static Dictionary<(int x, int y), (int x, int y)> 
        FindExistingConnections(Trace[,] circuit, HashSet<(int x, int y)> exitPoints)
    {
        Dictionary<(int x, int y), (int x, int y)> connections = new();
        foreach ((int x, int y) exit in exitPoints)
        {
            if (connections.ContainsKey(exit))
                continue;
            (int x, int y) emptyNeighbour = circuit[exit.x, exit.y].Offsets
                .Apply(x => exit.Offset(x))
                .Pick(x => circuit[x.x, x.y].Replacable);
            
            (int x, int y) connectedTo = FindConnection(circuit, exit, emptyNeighbour);
            
            connections.Add(exit, connectedTo);
            connections.TryAdd(connectedTo, exit);
        }
        return connections;
    }
    
    private static (int x, int y) FindConnection(Trace[,] circuit, (int x, int y) current, (int x, int y) previous)
    {
        while (true)
        {
            Trace selected = circuit[current.x, current.y];
            if (selected.Replacable)
                return previous;
            ((int x, int y), (int x, int y)) offsets = selected.Offsets;
            (int x, int y) next = current.Offset(offsets.Item1.Offset(current) == previous ? offsets.Item2 : offsets.Item1);
            previous = current;
            current = next;
        }
    }
}