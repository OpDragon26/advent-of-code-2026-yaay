namespace AOC2026.Lib;

public class MazeSolver<T>(T[,] Grid, Func<T[,], (int x, int y), List<(int x, int y)>> directions, List<(int x, int y)> path, (int x, int y) current, (int x, int y) previous)
{
    
    public readonly List<(int x, int y)> Path = new(path);
    public readonly (int x, int y) Current = current;
    
    public static List<(int x, int y)> Solve(
        T[,] Grid, 
        Func<T[,], (int x, int y), List<(int x, int y)>> directions, 
        (int x, int y) start, 
        Func<MazeSolver<T>, bool> winCondition)
    {
        Queue<MazeSolver<T>> searchTree = new();
        searchTree.Enqueue(new MazeSolver<T>(Grid, directions, new(), start, (-1, -1)));
        while (true)
        {
            MazeSolver<T> branch = searchTree.Dequeue();
            branch.Step(searchTree);
            if (winCondition(branch))
                return branch.Path;
        }
    }

    private void Step(Queue<MazeSolver<T>> searchTree)
    {
        Path.Add(Current);
        foreach ((int x, int y) dir in directions(Grid, Current))
            if (dir != previous)
                searchTree.Enqueue(new MazeSolver<T>(Grid, directions, Path, dir, Current));
    }
}