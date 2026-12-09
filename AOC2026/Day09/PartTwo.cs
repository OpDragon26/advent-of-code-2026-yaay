namespace AOC2026.Day09;

public class PartTwo : PartOne
{
    protected override string Solve(Trace[,] input)
    {
        FillCircuitBoardPartial(input);
        
        
        
        ulong sum = 0;
        for (uint i = 1; i < input.GetLength(0)-1; i++)
        for (uint j = 1; j < input.GetLength(1)-1; j++)
            sum += input[i, j].PrintTime * (j + ((i - 1) * 1000));
        return sum.ToString();
    }
}