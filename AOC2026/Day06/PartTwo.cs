using AOC2026.Lib;

namespace AOC2026.Day06;

public class PartTwo() : Solution(6)
{
    private Dictionary<int, List<int>> Connections = new();
    private Dictionary<int, Dictionary<int, int>> Distances = new();
    private Dictionary<int, (int x, int y)> KnownCoordinates = new() { {1, (47,30)}, {2, (29,59)}, {3, (56,35)}, };

    private HashSet<int> DistancesKnownTo = new();
    
    protected override string Solve(string[] input)
    {
        Connections = new();
        Distances = new();
        DistancesKnownTo = new();
        KnownCoordinates = new() { {1, (47,30)}, {2, (29,59)}, {3, (56,35)}, };
        
        foreach (string line in input)
        {
            string[] data = line.Split('-');
            int first = int.Parse(data[0]);
            int[] connection = data[1].Split(',').Select(int.Parse).ToArray();

            foreach (int c in connection)
                Connect(first, c);
        }

        foreach (int origin in KnownCoordinates.Keys)
            CalculateDistances(origin);
        
        (int x, int y)[] CoordinateCandidates = FindCoordinateCandidates(2026);
        //Console.WriteLine(string.Join(' ', Distances[2026].Values));
        while (CoordinateCandidates.Length > 1)
        {
            FindUnambiguousCoordinates();
            foreach (int origin in KnownCoordinates.Keys)
                CalculateDistances(origin);
            CoordinateCandidates = FindCoordinateCandidates(2026);
        }

        (int x, int y) found = CoordinateCandidates[0];
        return $"{found.x},{found.y}";
    }

    private void Connect(int first, int second)
    {
        if (Connections.ContainsKey(first))
            Connections[first].Add(second);
        else
            Connections[first] = [second];
                
        if (Connections.ContainsKey(second))
            Connections[second].Add(first);
        else
            Connections[second] = [first];
    }

    private void CalculateDistances(int origin)
    {
        if (DistancesKnownTo.Contains(origin))
            return;
        
        HashSet<int> Checked = [];
        HashSet<int> Candidates = [origin];
        
        int distance = 0;
        
        while (true)
        {
            Candidates.RemoveWhere(Checked.Contains);
            if (Candidates.Count == 0) break;
            Checked.AddRange(Candidates);
            
            HashSet<int> NewNumbers = [];
            foreach (int light in Candidates)
            {
                if (!Distances.ContainsKey(light))
                    Distances.Add(light, new Dictionary<int, int>());
                Distances[light][origin] = distance;
                NewNumbers.AddRange(Connections[light].Where(c => !Checked.Contains(c)));
            }
            Candidates = NewNumbers;
            distance++;
        }
        DistancesKnownTo.Add(origin);
    }

    private void FindUnambiguousCoordinates()
    {
        Dictionary<int, (int x, int y)> Found = new();
        
        foreach (int origin in Connections.Keys.Where(c => !KnownCoordinates.ContainsKey(c)))
        {
            (int x, int y)[] Candidates = FindCoordinateCandidates(origin);
            if (Candidates.Length == 1)
                Found.Add(origin, Candidates[0]);
        }
        
        if (Found.Count == 0)
            throw new Exception(":(");
            
        foreach (KeyValuePair<int, (int x, int y)> coordinates in Found)
            KnownCoordinates.Add(coordinates.Key, coordinates.Value);
    }
    
    private (int x, int y)[] FindCoordinateCandidates(int origin)
    {
        List<(int x, int y)> Candidates = new();
        Dictionary<int, int> distances = Distances[origin];
        
        // Calculates all lights with the same manhattan distance to known coordinate 1 (47,30)
        for (int i = 0; i < distances[1]; i++)
        {
            Candidates.Add(KnownCoordinates[1].Offset((i, distances[1] - i)));
            Candidates.Add(KnownCoordinates[1].Offset((-i, distances[1] - i)));
            Candidates.Add(KnownCoordinates[1].Offset((i, i - distances[1])));
            Candidates.Add(KnownCoordinates[1].Offset((-i, i - distances[1])));
        }

        // Checks each of those points if they're the same manhattan distance from each of the known coordinates
        foreach (var light in KnownCoordinates)
            Candidates = Candidates.Where(c => c.OrthogonalDistance(light.Value) == distances[light.Key]).ToList();
        
        return Candidates.ToArray();
    }
}