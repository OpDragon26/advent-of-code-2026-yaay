using AOC2026.Lib;

namespace AOC2026.Day09;

public class Hole(Trace[,] circuit, HashSet<(int x, int y)> traces)
{
    public readonly HashSet<(int x, int y)> Traces = traces;
    private readonly Trace[,] Circuit = circuit;

    public override string ToString()
    {
        return string.Join(' ', Traces);
    }
}