namespace AOC2026.Day07;

public class PartTwo() : Solution(7)
{
    protected override string Solve(string[] input)
    {
        Dictionary<string, (int x, int y)> KnownCoordinates = new();
        Dependency[] Dependencies = input.Select(d => Dependency.Parse(KnownCoordinates, d)).ToArray();

        int iteration = 0;
        int prevCount = KnownCoordinates.Count;
        
        while (!KnownCoordinates.ContainsKey("X"))
        {
            List<(string key, (int x, int y) value)> Results = new();
            foreach (var dependency in Dependencies)
                if (dependency.TrySatisfy(out var result))
                    Results.Add(result);
            foreach (var result in Results)
                KnownCoordinates.TryAdd(result.key, result.value);
            
            if (KnownCoordinates.Count != prevCount)
                Console.WriteLine($"{iteration}:{KnownCoordinates.Count}");
            if (iteration % 1000 == 0 && iteration != 0)
            {
                //Console.WriteLine(string.Join("\n\n", Dependencies));
                throw new Exception();
            }
            
            iteration++;
            prevCount = KnownCoordinates.Count;
        }
        
        return KnownCoordinates["X"].ToString();
    }
}