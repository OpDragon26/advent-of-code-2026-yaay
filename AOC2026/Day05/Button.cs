using AOC2026.Lib;

namespace AOC2026.Day05;

public abstract class Button
{
    public abstract int Apply(int value, bool safetyFeature = false);

    public static Button Parse(string line)
    {
        string btn = Strip(line);
        if (btn == "oct")
            return new OctalButton();
        if (btn == "bksp")
            return new BspButton();
        if (btn.Contains("->"))
            return new ReplaceButton(btn[0], btn[3]);
        if (btn[0] == '*')
            return new MultiplyButton(btn[1].ToInt());
        if (btn[0] == '/')
            return new DivideButton(btn[1].ToInt());
        return new AppendButton(int.Parse(btn));
    }

    private static string Strip(string line)
    {
        return line[1..^1];
    }
}

public class AppendButton(int v) : Button
{
    public override int Apply(int value, bool safetyFeature = false)
    {
        int a = int.Parse($"{value}{v}");
        return safetyFeature ? (a > 9999 ? value : a) : a;
    }
}

public class MultiplyButton(int v) : Button
{
    public override int Apply(int value, bool safetyFeature = false)
    {
        int a = value * v;
        return safetyFeature ? (a > 9999 ? value : a) : a;
    }
}

public class DivideButton(int v) : Button
{
    public override int Apply(int value, bool safetyFeature = false)
    {
        int a = value / v;
        return safetyFeature ? (a > 9999 ? value : a) : a;
    }
}

public class ReplaceButton(char from, char to) : Button
{
    public override int Apply(int value, bool safetyFeature = false)
    {
        int a = int.Parse($"{value}".Replace(from, to));
        return safetyFeature ? (a > 9999 ? value : a) : a;
    }
}

public class OctalButton : Button
{
    public override int Apply(int value, bool safetyFeature = false)
    {
        int a = int.Parse(Convert.ToString(value, 8));
        return safetyFeature ? (a > 9999 ? value : a) : a;
    }
}

public class BspButton : Button
{
    public override int Apply(int value, bool safetyFeature = false)
    {
        int a = (int)(value / 10f);
        return safetyFeature ? (a > 9999 ? value : a) : a;
    }
}