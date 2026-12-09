using AOC2026.Lib;

namespace AOC2026.Day09;

public class PartTwo : PartOne
{
    protected override string Solve(Trace[,] input)
    {
        FillCircuitBoardPartial(input);
        Print(input);
        
        (int x, int y) start = FindStartingCoordinates(input); // start is always F
        (int x, int y) current = start.Offset((1, 0));

        Queue<Solver> searchTree = new();
        searchTree.Enqueue(new(input, new(), start, current, start, 0));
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
}