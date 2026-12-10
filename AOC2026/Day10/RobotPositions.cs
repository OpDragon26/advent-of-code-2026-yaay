using AOC2026.Lib;

namespace AOC2026.Day10;

public readonly struct RobotPositions : IEquatable<RobotPositions>
{
    public readonly (int x, int y)[] Positions;

    public RobotPositions(int count, (int x, int y) init)
    {
        Positions = new (int x, int y)[count];
        for (int i = 0; i < count; i++)
            Positions[i] = init;
    }

    public RobotPositions(RobotPositions origin, (int x, int y) offset)
    {
        Positions = origin.Positions.Select(x => x.Offset(offset)).ToArray();
    }

    public RobotPositions((int x, int y)[] positions)
    {
        Positions = positions;
    }

    public override string ToString() => string.Join(", ", Positions);
    public override bool Equals(object? obj) => 
        obj is not null
        && Positions.SequenceEqual(((RobotPositions)obj).Positions);

    public bool Equals(RobotPositions other) => Positions.SequenceEqual(other.Positions);
    public override int GetHashCode()
    {
        int hash = 17;
        foreach ((int x, int y) pos in Positions)
            hash = hash * 23 + pos.GetHashCode();
        return hash;
    }
}