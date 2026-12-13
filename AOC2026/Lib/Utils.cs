using System.Runtime.Intrinsics.X86;

namespace AOC2026.Lib;

public static class Utils
{
    public static (int x, int y) Offset(this (int x, int y) origin, (int x, int y) offset)
    {
        return (origin.x + offset.x, origin.y + offset.y);
    }
    
    public static (int x, int y) FindOffsetTo(this (int x, int y) origin, (int x, int y) target)
    {
        return (target.x - origin.x, target.y - origin.y);
    }

    public static T Pick<T>(this (T, T) origin, Func<T, bool> predicate)
    {
        if (predicate(origin.Item1))
            return origin.Item1;
        return origin.Item2;
    }

    public static int Count<T>(this T[,] array, Func<T, bool> predicate)
    {
        int count = 0;
        for (int i = 0; i < array.GetLength(0); i++)
        for (int j = 0; j < array.GetLength(1); j++)
            if (predicate(array[i, j]))
                count++;
        return count;
    }
    
    public static bool Contains<T>(this T[,] array, Func<T, bool> predicate)
    {
        for (int i = 0; i < array.GetLength(0); i++)
        for (int j = 0; j < array.GetLength(1); j++)
            if (predicate(array[i, j]))
                return true;
        return false;
    }

    public static void Replace<T>(this T[,] array, T from, T newItem) where T : IEquatable<T>
    {
        for (int i = 0; i < array.GetLength(0); i++)
        for (int j = 0; j < array.GetLength(1); j++)
            if (array[i, j].Equals(from))
                array[i, j] = newItem;
    }

    public static (T2 x, T2 y) Apply<T1, T2>(this (T1 x, T1 y) origin, Func<T1, T2> func)
    {
        return (func(origin.x), func(origin.y));
    }

    public static bool Any<T>(this (T, T) origin, Func<T, bool> predicate)
    {
        return predicate(origin.Item1) || predicate(origin.Item2);
    }

    public static (int x, int y) ParseCoordinate(string coords)
    {
        string[] parts = coords.Split(',');
        return (int.Parse(parts[0]), int.Parse(parts[1]));
    }

    public static int ToInt(this char c)
    {
        return c - '0';
    }

    public static T[][] CombinationsDistinct<T>(this T[] input, int limit)
    {
        List<T[]> combinations = new();
        
        for (int i = 0; i < 1 << input.Length; i++)
        {
            if (Popcnt.PopCount((uint)i) > limit)
                continue;

            List<T> combination = new();
            for (int j = 0; j < input.Length; j++)
                if (((1 << j) & i) != 0)
                    combination.Add(input[j]);
            combinations.Add(combination.ToArray());
        }
        
        return combinations.ToArray();
    }

    public static List<T>[] Combinations<T>(this IEnumerable<T> input, int limit)
    {
        if (limit == 1)
            return input.Select(a => new List<T>([a])).ToArray();
        List<List<T>> combinations = input.Combinations<T>(limit - 1).ToList();
        foreach (T item in input)
        {
            List<List<T>> newSet = input.Combinations<T>(limit - 1).ToList();
            foreach (List<T> list in newSet)
            {
                list.Add(item);
                combinations.Add(list);
            }
        }
        return combinations.ToArray();
    }

    public static Queue<T>[] DivvyUp<T>(this Queue<T> source, int parts)
    {
        Queue<T>[] result = new Queue<T>[parts];
        for (int i = 0; i < parts; i++)
            result[i] = new Queue<T>();

        int index = 0;
        while (source.Count > 0)
        {
            result[index].Enqueue(source.Dequeue());
            index = (index + 1) % parts;
        }
        return result;
    }

    public static HashSet<T> DistinctHash<T>(this IEnumerable<T> enumerable)
    {
        return new HashSet<T>(enumerable);
    }
    
    public static void AddRange<T>(this HashSet<T> set, IEnumerable<T> collection)
    {
        foreach (var item in collection)
            set.Add(item);
    }

    public static int OrthogonalDistance(this (int x, int y) first, (int x, int y) second)
    {
        return Math.Abs(first.x - second.x) + Math.Abs(first.y - second.y);
    }
}