using AOC2026.Lib;

namespace AOC2026.Day09;

public class PartTwo : PartOne
{
    protected override string Solve(Trace[,] input)
    {
        FillCircuitBoardPartial(input);
        Print(input);
        
        HashSet<(int x, int y)> exitPoints = FindExitPoints(input);
        Dictionary<(int x, int y), (int x, int y)> connections = FindExistingConnections(input, exitPoints);
        
        return "";
    }

    private static (int x, int y) FindStartingCoordinates(Trace[,] circuit)
    {
        for (int i = 1; i < circuit.GetLength(0)-1; i++)
        for (int j = 1; j < circuit.GetLength(1)-1; j++)
            if (circuit[i, j].Char != '#')
                return (i, j);
        throw new Exception("???");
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

    private static void Connect(Dictionary<(int x, int y), (int x, int y)> connections, 
        (int x, int y) b, (int x, int y) c)
    {
        
        (int x, int y) a = connections[b];
        (int x, int y) d = connections[c];
        connections[a] = d;
        connections[d] = a;
        connections.Remove(b);
        connections.Remove(c);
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
            else if (circuit[i, j - 1].Replacable)
                numbered[i, j] = numbered[i, j - 1];
            else
                numbered[i, j] = groupNumber++;
        }

        /*
        for (int i = 0; i < numbered.GetLength(1); i++)
        {
            for (int j = 0; j < numbered.GetLength(0); j++)
                Console.Write(numbered[j,i].ToString().PadRight(4, ' '));
            Console.WriteLine();
        }
        */
        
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