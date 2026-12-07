using AOC2026.Lib;

namespace AOC2026.Day07;

public abstract class Dependency(Dictionary<string, (int x, int y)> knownCoordinates)
{
    public abstract bool Satisfied { get; }

    public abstract bool TrySatisfy(out (string key, (int x, int y) value) result);
    protected Dictionary<string, (int x, int y)> KnownCoordinates = knownCoordinates;

    public static Dependency Parse(Dictionary<string, (int x, int y)> knownCoordinates, string input)
    {
        string[] tokens = input.Split();
        if (tokens[2] == "at") // absolute
            return new RootNode(knownCoordinates, tokens[0], Utils.ParseCoordinate(tokens[3]));
        if (tokens[2] == "between")
            return new BetweenNode(knownCoordinates, tokens[0], tokens[3], tokens[5]);
        // relative
        return new RelativeNode(knownCoordinates, tokens[4], tokens[0], Utils.ParseCoordinate(tokens[2]));
    }
}

public class RootNode(Dictionary<string, (int x, int y)> knownCoordinates,string name, (int x, int y) value) : Dependency(knownCoordinates)
{
    public readonly (int x, int y) Value = value;
    public readonly string Name = name;
    private bool satisfied;
    public override bool Satisfied => satisfied;

    public override bool TrySatisfy(out (string key, (int x, int y) value) result)
    {
        result = (Name, Value);
        satisfied = true;
        return true;
    }

    public override string ToString()
    {
        return $"Root: {Name} - {Value}";
    }
}

public class RelativeNode(Dictionary<string, (int x, int y)> knownCoordinates, string origin, string target, (int x, int y) offset) : Dependency(knownCoordinates)
{
    public readonly (int x, int y) Offset = offset; // origin + offset = target
    public readonly string Origin = origin;
    public readonly string Target = target;
    private bool satisfied;
    public override bool Satisfied => satisfied;

    public override string ToString()
    {
        return $"Relative: with offset {Offset}" +
               $"\n|Origin: {Origin} - {(KnownCoordinates.TryGetValue(Origin, out var origin) ? origin : "Not Found")}" +
               $"\n|Target: {Target} - {(KnownCoordinates.TryGetValue(Target, out var target) ? target : "Not Found")}" +
               $"\n\\{(Satisfied ? "Satisfied" : "Not satisfied")}";
    }

    public override bool TrySatisfy(out (string key, (int x, int y) value) result)
    {
        if (knownCoordinates.TryGetValue(Origin, out var origin))
        {
            if (knownCoordinates.ContainsKey(Target))
            {
                result = ("", (-1,-1));
                satisfied = true;
                return false;
            }
            
            (int x, int y) target = origin.Offset(Offset);
            
            result = (Target, target);
            satisfied = true;
            return true;
        }
        
        else if (knownCoordinates.TryGetValue(Target, out var target))
        {
            (int x, int y) foundOrigin = target.Offset(Offset.Apply(x => -x));

            result = (Origin, foundOrigin);
            satisfied = true;
            return true;
        }
        
        result = ("", (-1,-1));
        return false;
    }
}

public class BetweenNode(Dictionary<string, (int x, int y)> knownCoordinates, string middle, string sourceOne, string sourceTwo) : Dependency(knownCoordinates)
{
    public readonly string Middle = middle;
    public readonly string SourceOne = sourceOne;
    public readonly string SourceTwo = sourceTwo;
    private bool satisfied;
    public override bool Satisfied => satisfied;

    public override string ToString()
    {
        return $"Between:" +
               $"\n|One: {SourceOne} - {(KnownCoordinates.TryGetValue(SourceOne, out var one) ? one : "Not Found")}" +
               $"\n|Middle: {Middle} - {(KnownCoordinates.TryGetValue(Middle, out var middle) ? middle : "Not Found")}" +
               $"\n|Two: {SourceTwo} - {(KnownCoordinates.TryGetValue(SourceTwo, out var two) ? two : "Not Found")}" +
               $"\n\\{(Satisfied ? "Satisfied" : "Not satisfied")}";
    }

    public override bool TrySatisfy(out (string key, (int x, int y) value) result)
    {
        if (knownCoordinates.TryGetValue(Middle, out var middle))
        {
            // found middle
            if (knownCoordinates.TryGetValue(SourceOne, out var sourceOne))
            {
                //found all
                if (knownCoordinates.ContainsKey(SourceTwo))
                {
                    result = ("", (-1,-1));
                    satisfied = true;
                    return false;
                }
                
                // found middle & source 1, looking for source 2
                
                (int x, int y) offset = sourceOne.FindOffsetTo(middle);
                (int x, int y) foundTarget = middle.Offset(offset);

                satisfied = true;
                result = (SourceTwo, foundTarget);
                return true;
            }
            if (knownCoordinates.TryGetValue(SourceTwo, out var sourceTwo))
            {
                // found middle & source 2, looking for source 1
                
                (int x, int y) offset = sourceTwo.FindOffsetTo(middle);
                (int x, int y) foundSource = middle.Offset(offset);
                
                satisfied = true;
                result = (SourceOne, foundSource);
                return true;
            }
            
            // only found middle (insufficient)
            result = ("", (-1,-1));
            return false;
        }
        else if (knownCoordinates.TryGetValue(SourceOne, out var first) &&
                 knownCoordinates.TryGetValue(SourceTwo, out var second))
        {
            result = (Middle, first.Offset(second).Apply(x => x/2));
            satisfied = true;
            return true;
        }
        
        // insufficient
        result = ("", (-1,-1));
        return false;
    }
}