namespace AOC2026.Day07;

public class PartTwo() : Solution(7)
{
    protected override string Solve(string[] input)
    {
        /*
         *  Translate input into SMT-LIB2
         * 
         * Root dependency
         * Not directly converted, but replaced in other statements
         *
         * Relative dependency
         * JDTHJ is -358,-6 from FFRRK
         *
         * (declare-const JDTHJx Real)
         * (declare-const JDTHJy Real)
         * (declare-const FFRRKx Real)
         * (declare-const FFRRKy Real)
         * (assert (= (- FFRRKx 358) JDTHJx))
         * (assert (= (- FFRRKy 6) JDTHJy))
         *
         * Between dependency
         * TCSN is between SCFNRR and MCTJP
         *
         * (declare-const TCSNx Real)
         * (declare-const TCSNy Real)
         * (declare-const SCFNRRx Real)
         * (declare-const SCFNRRy Real)
         * (declare-const MCTJPx Real)
         * (declare-const MCTJPy Real)
         *
         * (assert (= (/ (+ SCFNRRx MCTJPx) 2) TCSNx))
         * (assert (= (/ (+ SCFNRRy MCTJPy) 2) TCSNy))
         */
        
        Dependency[] Dependencies = input.Select(Dependency.Parse).ToArray();
        Dictionary<string, (int x, int y)> KnownCoordinates = ExtractConstants(Dependencies);
        HashSet<string> Unknowns = ExtractUnknowns(Dependencies);
        
        List<string> SMTFile = ["(echo \"starting Z3...\")"];
        foreach (string unknown in Unknowns)
            SMTFile.AddRange(UnknownDefinition(unknown));
        foreach (Dependency dependency in Dependencies)
            SMTFile.AddRange(dependency.Assertion(KnownCoordinates));
        
        SMTFile.AddRange(
        [
            "(check-sat)",
            "(echo \"Xx\")",
            "(get-value (Xx))",
            "(echo \"Xy\")",
            "(get-value (Xy))",
        ]);
        
        File.WriteAllLines("smt-output.txt", SMTFile);
        
        return "SMT-LIB2 input written to 'smt-output.txt'";
    }

    private Dictionary<string, (int x, int y)> ExtractConstants(Dependency[] Dependencies)
    {
        Dictionary<string, (int x, int y)> KnownCoordinates = new();
        foreach (Dependency dependency in Dependencies.Where(d => d.Sort == Dependency.Type.Root))
        {
            RootNode root = (RootNode)dependency;
            KnownCoordinates.Add(root.Name, root.Value);
        }
        return KnownCoordinates;
    }
    
    private HashSet<string> ExtractUnknowns(Dependency[] Dependencies)
    {
        HashSet<string> Unknowns = [];
        foreach (Dependency dependency in Dependencies)
        {
            if (dependency.Sort == Dependency.Type.Between)
            {
                BetweenNode between = (BetweenNode)dependency;
                Unknowns.Add(between.Middle);
                Unknowns.Add(between.SourceTwo);
                Unknowns.Add(between.SourceOne);
            }
            else if (dependency.Sort == Dependency.Type.Relative)
            {
                RelativeNode relative = (RelativeNode)dependency;
                Unknowns.Add(relative.Target);
                Unknowns.Add(relative.Origin);
            }
        }
        return Unknowns;
    }
    
    private string[] UnknownDefinition(string name)
    {
        return [
            $"(declare-const {name}x Real)",
            $"(declare-const {name}y Real)",
        ];
    }
}