using AOC2026.Lib;

namespace AOC2026.Day06;

public class PartOne() : Solution(6)
{
    protected override string Solve(string[] input)
    {
        Dictionary<int, List<int>> Connections = new();
        foreach (string line in input)
        {
            string[] data = line.Split('-');
            int first = int.Parse(data[0]);
            int[] connection = data[1].Split(',').Select(int.Parse).ToArray();

            foreach (int c in connection)
            {
                if (Connections.ContainsKey(first))
                    Connections[first].Add(c);
                else
                    Connections[first] = [c];
                
                if (Connections.ContainsKey(c))
                    Connections[c].Add(first);
                else
                    Connections[c] = [first];
            }
        }
        
        Dictionary<int, int> Distance = new();
        HashSet<int> Checked = [];
        HashSet<int> Candidates = new HashSet<int>(Connections.Where(c => c.Value.Count == 2).Select(c => c.Key));

        int distance = 0;
        while (true)
        {
            Candidates.RemoveWhere(Checked.Contains);
            if (Candidates.Count == 0) break;
            Checked.AddRange(Candidates);
            
            HashSet<int> NewNumbers = [];
            foreach (int light in Candidates)
            {
                Distance.Add(light, distance);
                NewNumbers.AddRange(Connections[light].Where(c => !Checked.Contains(c)));
            }
            Candidates = NewNumbers;
            distance++;
        }
        
        return Distance.MaxBy(c => c.Value).Key.ToString();
    }
}