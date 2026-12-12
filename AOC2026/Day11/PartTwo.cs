using System.Diagnostics;
using AOC2026.Lib;

namespace AOC2026.Day11;

public class PartTwo : PartOne
{
    protected override string Solve(Instruction[] input)
    {
        int depth = 0;
        Queue<long> candidates = new();
        candidates.Enqueue(2026);
        
        Stopwatch cycle = Stopwatch.StartNew();
        Stopwatch permanent = Stopwatch.StartNew();
        
        foreach (Instruction instruction in input.Reverse())
        {
            depth++;
            Queue<long> results = new(Math.Max(candidates.Count, candidates.Count * 2));
            while (candidates.Count > 0)
                foreach (long i in instruction.Reverse(candidates.Dequeue()))
                    results.Enqueue(i);
            candidates = results;
            
            Console.WriteLine($"depth: {depth} : {candidates.Count} in time {cycle.Elapsed} | {permanent.Elapsed}");
            cycle.Restart();
        }
        return new HashSet<long>(candidates).Count.ToString();
    }
}