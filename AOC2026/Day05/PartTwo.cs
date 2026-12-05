using AOC2026.Lib;

namespace AOC2026.Day05;

public class PartTwo() : Solution(5)
{
    protected override string Solve(string[] input)
    {
        Button[] buttons = input.Select(Button.Parse).ToArray();

        HashSet<int> Numbers = [];
        HashSet<int> Candidates = [0];

        while (true)
        {
            Candidates.RemoveWhere(Numbers.Contains);
            if (Candidates.Count == 0) break;
            Numbers.AddRange(Candidates);
            
            HashSet<int> NewNumbers = [];
            foreach (int num in Candidates)
            {
                Numbers.Add(num);
                foreach (Button button in buttons)
                    NewNumbers.Add(button.Apply(num, true));
            }
            Candidates = NewNumbers;
        }
        return Numbers.Sum().ToString();
    }

    protected override string[] ParseInput(string[] lines)
    {
        return lines[0].Split();
    }
}