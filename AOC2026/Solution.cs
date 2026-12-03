using System;
using System.Diagnostics;
using System.IO;

namespace AOC2026;

public abstract class Solution<T>(int day, bool separateTest = false, int part = -1)
{
    private readonly string Day = $"Day{day.ToString().PadLeft(2, '0')}";
    protected bool TestRun;
    private string TestName => separateTest ? $"Test{part}.txt" : "Test.txt";

    protected abstract string Solve(T input);
    protected abstract T ParseInput(string[] lines);

    private T ParseFile(string file)
    {
        return ParseInput(File.ReadAllLines(file));
    }

    private string SolveFile(string file)
    {
        return Solve(ParseFile(file));
    }
    
    public string Test(bool benchmark = true)
    {
        TestRun = true;
        Stopwatch sw = Stopwatch.StartNew();
        
        string solution = SolveFile(Path.Combine(Day, "Input", TestName));
        
        sw.Stop();
        if (benchmark)
            Console.WriteLine($"Test completed in {sw.ElapsedMilliseconds} ms");
        
        return Format(solution);
    }
    
    public string Complete(bool benchmark = true)
    {
        TestRun = false;
        Stopwatch sw = Stopwatch.StartNew();
        
        string solution = SolveFile(Path.Combine(Day, "Input", "Input.txt"));
        
        sw.Stop();
        if (benchmark)
            Console.WriteLine($"Complete input completed in {sw.ElapsedMilliseconds} ms");
        
        return Format(solution);
    }

    private string Format(string result)
    {
        return $"Result: {result}";
    }
}

public abstract class Solution(int day) : Solution<string[]>(day)
{
    protected override string[] ParseInput(string[] lines)
    {
        return lines;
    }
}