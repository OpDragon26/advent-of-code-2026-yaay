namespace AOC2026.Day09;

public struct Trace(char c) : IEquatable<Trace>
{
    public char Char = c;
    public bool Replacable => Char == '.';

    public Compat Bottom => Char == '.' 
        ? Compat.Any 
        : (HasBottomConnection.Contains(Char) 
            ? Compat.Open 
            : Compat.Closed);
    public Compat Top => Char == '.' 
        ? Compat.Any 
        : (HasTopConnection.Contains(Char) 
            ? Compat.Open 
            : Compat.Closed);
    public Compat Right => Char == '.' 
        ? Compat.Any 
        : (HasRightConnection.Contains(Char) 
            ? Compat.Open 
            : Compat.Closed);
    public Compat Left => Char == '.' 
        ? Compat.Any 
        : (HasLeftConnection.Contains(Char) 
            ? Compat.Open 
            : Compat.Closed);

    public bool FitsTo(Compat bottom, Compat top, Compat left, Compat right)
    {
        return Char switch
        {
            '|' => bottom != Compat.Closed && top != Compat.Closed && right != Compat.Open && left != Compat.Open,
            '-' => right != Compat.Closed && left != Compat.Closed && bottom != Compat.Open && top != Compat.Open,
            'F' => bottom != Compat.Closed && right != Compat.Closed && top != Compat.Open && left != Compat.Open,
            '7' => bottom != Compat.Closed && left != Compat.Closed && top != Compat.Open && right != Compat.Open,
            'J' => top != Compat.Closed && left != Compat.Closed && bottom != Compat.Open && right != Compat.Open,
            'L' => top != Compat.Closed && right != Compat.Closed && left != Compat.Open && bottom != Compat.Open,
            _ => false
        };
    }

    public ((int x, int y) first, (int x, int y) second) Offsets => Char switch
    {
        '|' => ((0, 1), (0, -1)),
        '-' => ((1, 0), (-1, 0)),
        'F' => ((1, 0), (0, 1)),
        '7' => ((-1, 0), (0, 1)),
        'J' => ((-1, 0), (0, -1)),
        'L' => ((1, 0), (0, -1)),
        _ => ((0, 0), (0, 0))
    };

    public ulong PrintTime => Char switch
    {
        '|' => 2,
        '-' => 3,
        'F' => 5,
        '7' => 7,
        'L' => 11,
        'J' => 13,
        _ => 0
    };
    
    private static readonly HashSet<char> HasBottomConnection = ['F','7','|'];
    private static readonly HashSet<char> HasTopConnection = ['L','J','|'];
    private static readonly HashSet<char> HasRightConnection = ['F','L','-'];
    private static readonly HashSet<char> HasLeftConnection = ['7','J','-'];

    public override string ToString()
    {
        return Char.ToString();
    }

    public override int GetHashCode()
    {
        return Char.GetHashCode();
    }

    public bool Equals(Trace other)
    {
        return Char == other.Char;
    }
}