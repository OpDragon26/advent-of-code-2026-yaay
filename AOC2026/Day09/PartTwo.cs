namespace AOC2026.Day09;

public class PartTwo : PartOne
{
    protected override string Solve(Trace[,] input)
    {
        FillCircuitBoardPartial(input);
        return Sum(input).ToString();
    }

    private static HashSet<(int x, int y)>[] IdentifyGaps(Trace[,] circuit)
    {
        HashSet<(int x, int y)> accountedFor = new();
        List<HashSet<(int x, int y)>> gapsFound = new();
        
        for (int i = 1; i < circuit.GetLength(0) - 1; i++)
        for (int j = 1; j < circuit.GetLength(1) - 1; j++)
        {
            
        }
        
        return gapsFound.ToArray();
    }
    
    
}