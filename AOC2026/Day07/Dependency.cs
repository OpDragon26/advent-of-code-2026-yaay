using AOC2026.Lib;

namespace AOC2026.Day07;

public abstract class Dependency()
{
    public Type Sort;

    public virtual string[] Assertion(Dictionary<string, (int x, int y)> knownCoordinates)
    {
        return [];
    }
    public static Dependency Parse(string input)
    {
        string[] tokens = input.Split();
        if (tokens[2] == "at") // absolute
            return new RootNode(tokens[0], Utils.ParseCoordinate(tokens[3])) { Sort = Type.Root };
        if (tokens[2] == "between")
            return new BetweenNode(tokens[0], tokens[3], tokens[5]) { Sort = Type.Between };
        // relative
        return new RelativeNode(tokens[4], tokens[0], Utils.ParseCoordinate(tokens[2])) { Sort = Type.Relative };
    }

    public enum Type
    {
        Root,
        Between,
        Relative
    }
}

public class RootNode(string name, (int x, int y) value) : Dependency
{
    public readonly (int x, int y) Value = value;
    public readonly string Name = name;
}

public class RelativeNode(string origin, string target, (int x, int y) offset) : Dependency
{
    public readonly (int x, int y) Offset = offset; // origin + offset = target
    public readonly string Origin = origin;
    public readonly string Target = target;

    public override string[] Assertion(Dictionary<string, (int x, int y)> knownCoordinates)
    {
        // (assert (= (+ originX offsetX) targetX))
        // (assert (= (+ originY offsetY) targetY))
        string targetX = knownCoordinates.TryGetValue(Target, out var t1) ? t1.x.ToString() : $"{Target}x";
        string targetY = knownCoordinates.TryGetValue(Target, out var t2) ? t2.y.ToString() : $"{Target}y";
        string originX = knownCoordinates.TryGetValue(Origin, out var o1) ? o1.x.ToString() : $"{Origin}x";
        string originY = knownCoordinates.TryGetValue(Origin, out var o2) ? o2.y.ToString() : $"{Origin}y";
        
        return
        [
            $"(assert (= (+ {originX} {Offset.x}) {targetX}))",
            $"(assert (= (+ {originY} {Offset.y}) {targetY}))",
        ];
    }
}

public class BetweenNode(string middle, string sourceOne, string sourceTwo) : Dependency
{
    public readonly string Middle = middle;
    public readonly string SourceOne = sourceOne;
    public readonly string SourceTwo = sourceTwo;

    public override string[] Assertion(Dictionary<string, (int x, int y)> knownCoordinates)
    {
        // (assert (= (/ (+ s1X s2X) 2) middleX))
        // (assert (= (/ (+ s1Y s2Y) 2) middleY))

        string middleX = knownCoordinates.TryGetValue(Middle, out var m1) ? m1.x.ToString() : $"{Middle}x";
        string middleY = knownCoordinates.TryGetValue(Middle, out var m2) ? m2.y.ToString() : $"{Middle}y";
        string s1X = knownCoordinates.TryGetValue(SourceOne, out var s11) ? s11.x.ToString() : $"{SourceOne}x";
        string s1Y = knownCoordinates.TryGetValue(SourceOne, out var s12) ? s12.y.ToString() : $"{SourceOne}y";
        string s2X = knownCoordinates.TryGetValue(SourceTwo, out var s21) ? s21.x.ToString() : $"{SourceTwo}x";
        string s2Y = knownCoordinates.TryGetValue(SourceTwo, out var s22) ? s22.y.ToString() : $"{SourceTwo}y";

        return
        [
            $"(assert (= (/ (+ {s1X} {s2X}) 2) {middleX}))",
            $"(assert (= (/ (+ {s1Y} {s2Y}) 2) {middleY}))",
        ];
    }

    
}