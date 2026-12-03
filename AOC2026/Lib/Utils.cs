namespace AOC2026.Lib;

public static class Utils
{
    public static (int x, int y) Offset(this (int x, int y) origin, (int x, int y) offset)
    {
        return (origin.x + offset.x, origin.y + offset.y);
    }
}