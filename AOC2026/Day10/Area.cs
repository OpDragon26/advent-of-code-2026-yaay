using AOC2026.Lib;

namespace AOC2026.Day10;

public class Area
{
    public readonly bool[,] Map;
    public readonly int[,] Distance;
    private readonly int Size;
    public (int x, int y) End => (Size - 2, Size - 2);
    
    public bool this[(int x, int y) i] => Map[i.x, i.y];
    
    public Area(List<string> lines, int offset)
    {
        Size = lines.Count;
        Map = new bool[Size, Size];
        for (int x = 0; x < Size; x++)
        for (int y = 0; y < Size; y++)
            Map[x, y] = lines[y][offset * (Size - 1) + x] != '#';
        Distance = CalculateDistances();
    }

    private int[,] CalculateDistances()
    {
        int[,] distances = new int[Size, Size];
        
        for (int x = 0; x < Size; x++)
        for (int y = 0; y < Size; y++)
            if (!Map[x, y])
                distances[x, y] = -1;

        distances[End.x, End.y] = 1;
        while (distances.Count(x => x == 0) != 0)
        {
            for (int x = 0; x < Size; x++)
            for (int y = 0; y < Size; y++)
                if (distances[x, y] > 0)
                    foreach (var offset in PartOne.OrthogonalOffsets)
                    {
                        var target = (x, y).Offset(offset);
                        if (distances[target.y, target.x] == 0)
                            distances[target.y, target.x] = distances[x, y] + 1;
                    }
        }
        
        return distances;
    }

    public void Print()
    {
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
                Console.Write(Map[x, y] ? '.' : '#');
            Console.WriteLine();
        }
    }
}