namespace AOC2026.Day09;

public class PartOne() : Solution<Trace[,]>(9)
{
    public static readonly Trace[] Candidates = [new('|'), new('-'), new('F'), new('7'), new('L'), new('J')];
    protected override string Solve(Trace[,] input)
    {
        FillCircuitBoardPartial(input);
        
        //Print(input);
        //FitCheck(input, 1, 2, new(), true);
        //Console.WriteLine(new Trace('L').FitsTo(Compat.Any, Compat.Open, Compat.Closed, Compat.Closed));
        
        return Sum(input).ToString();
    }

    protected static ulong Sum(Trace[,] input)
    {
        ulong sum = 0;
        for (uint i = 1; i < input.GetLength(0)-1; i++)
        for (uint j = 1; j < input.GetLength(1)-1; j++)
            sum += input[i, j].PrintTime * (j + ((i - 1) * 1000));
        return sum;
    }

    protected static void FillCircuitBoardPartial(Trace[,] input)
    {
        bool runLoop = true;
        while (runLoop)
        {
            HashSet<Trace> fits = new();
            runLoop = false;
            for (int i = 1; i < input.GetLength(0) - 1; i++)
            for (int j = 1; j < input.GetLength(1) - 1; j++)
            {
                if (!input[i, j].Replacable)
                    continue;
                
                FitCheck(input, (i, j), fits);

                if (fits.Count == 1)
                {
                    runLoop = true;
                    input[i, j] = fits.First();
                }
                
                fits.Clear();
            }
        }
    }

    private static void FitCheck(Trace[,] traces, (int x, int y) at, HashSet<Trace> fits, bool debug = false)
    {
        Compat top = traces[at.x, at.y - 1].Bottom;
        Compat bottom = traces[at.x, at.y + 1].Top;
        Compat right = traces[at.x + 1, at.y].Left;
        Compat left = traces[at.x - 1, at.y].Right;

        foreach (var trace in Candidates)
        {
            if (trace.FitsTo(bottom, top, left, right))
            {
                fits.Add(trace);
                if (debug)
                    Console.WriteLine(trace);
            }
        }
        
        if (debug)
        {
            Console.WriteLine($"FitCheck:" +
                              $"\nT: {top} {traces[at.x, at.y - 1]}" +
                              $"\nB: {bottom} {traces[at.x, at.y + 1]}" +
                              $"\nR: {right} {traces[at.x + 1, at.y]}" +
                              $"\nL: {left} {traces[at.x - 1, at.y]}" +
                              $"\nFits: {string.Join(' ', fits)}");
        }
    }
    
    protected override Trace[,] ParseInput(string[] lines)
    {
        Trace[,] traces = new Trace[lines[0].Length + 2, lines.Length + 2];
        for (int i = 0; i < lines.Length + 2; i++)
        for (int j = 0; j < lines[0].Length + 2; j++)
        {
            traces[j, i] = (i == 0 || i == lines.Length + 1 || j == 0 || j == lines[0].Length + 1)
                ? new('#')
                : new Trace(lines[i-1][j-1]);
        }
        
        //Print(traces);
        return traces;
    }

    protected static void Print(Trace[,] traces)
    {
        for (int i = 0; i < traces.GetLength(1); i++)
        {
            for (int j = 0; j < traces.GetLength(0); j++)
                Console.Write(traces[j,i]);
            Console.WriteLine();
        }
    }
}