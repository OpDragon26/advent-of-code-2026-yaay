namespace AOC2026.Day10;

public class Area
{
    public readonly bool[,] Map;
    private readonly int Size;
    public (int x, int y) End => (Size - 2, Size - 2);
    
    public Area(List<string> lines, int offset)
    {
        Size = lines.Count;
        Map = new bool[Size, Size];
        for (int x = 0; x < Size; x++)
        for (int y = 0; y < Size; y++)
            Map[x, y] = lines[y][offset * (Size - 1) + x] != '#';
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