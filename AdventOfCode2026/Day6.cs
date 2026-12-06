using AdventOfCodeClient;

namespace AdventOfCode2026;

[AocDay(2026, 6)]
public class Day6 : IAocDay
{
    public AocDayResult Solve(string[] input)
    {
        var shape = CreateShape(input);
        var result1 = shape[shape.Length/2][shape.Length/2];
        var result2 = FindCoordinates(shape, 2026, 47, 30, 29, 59, 56, 35);
        
        return new AocDayResult(result1, result2);
    }

    public static int[][] CreateShape(string[] input)
    {
        var lights = new Dictionary<int, HashSet<int>>();
        foreach (var line in input)
        {
            var sp =  line.Split('-');
            var from = int.Parse(sp[0]);
            var toArr = sp[1].Split(',').Select(int.Parse).ToArray();
            if (!lights.ContainsKey(from))
                lights[from] = [];
            lights[from].UnionWith(toArr);
            foreach (var to in toArr)
            {
                if (!lights.ContainsKey(to))
                    lights[to] = [];
                lights[to].Add(from);
            }
        }
        
        var side = (int)Math.Sqrt(lights.Count);
        var used = new HashSet<int>();
        var shape = new int[side][];
        for (var si = 0; si < side; si++)
            shape[si] = new int[side];
        
        var tl = lights.First(x => x.Value.Count == 2).Key;
        used.Add(tl);
        var next = lights[tl];
        var i = 0;
        var j = 0;
        shape[i][j] = tl;
        
        while (next.Count > 0)
        {
            var nextLight = lights.First(x => x.Value.IsSupersetOf(next) && !used.Contains(x.Key));
            i++;
            j++;
            shape[i][j] = nextLight.Key;
            HashSet<int> nextNext = [..nextLight.Value];
            nextNext.ExceptWith(next);
            next = nextNext;
            used.Add(nextLight.Key);
        }
        
        var tr = lights.First(x => x.Value.Count == 2 && !used.Contains(x.Key)).Key;
        used.Add(tr);
        i = 0;
        j = side - 1;
        shape[i][j] = tr;
        next = lights[tr];
        
        used.Remove(shape[side / 2][side / 2]);
        
        while (next.Count > 0)
        {
            var nextLight = lights.First(x => x.Value.IsSupersetOf(next) && !used.Contains(x.Key));
            i++;
            j--;
            shape[i][j] = nextLight.Key;
            HashSet<int> nextNext = [..nextLight.Value];
            nextNext.ExceptWith(next);
            next = nextNext;
            used.Add(nextLight.Key);
        }

        (int Di, int Dj)[] diffs = [(0, -1), (0, 1), (-1, 0), (1, 0)];
        
        while (shape.SelectMany(n => n).Any(n => n == 0))
        {
            for (var si = 0; si < side; si++)
            {
                for (var sj = 0; sj < side; sj++)
                {
                    if (shape[si][sj] != 0) 
                        continue;
                    
                    var near = new List<int>();
                    var nearZeroI = 0;
                    var nearZeroJ = 0;
                    foreach (var d in diffs)
                    {
                        var (ni, nj) = (si+d.Di, sj+d.Dj);
                        if (ni < 0 || ni >= side || nj < 0 || nj >= side)
                            continue;
                        if (shape[ni][nj] > 0)
                        {
                            near.Add(shape[ni][nj]);
                        }
                        else
                        {
                            nearZeroI = ni;
                            nearZeroJ = nj;
                        }
                    }

                    if (near.Count == 3)
                    {
                        var nextLight = lights.First(x => x.Value.IsSupersetOf(near) && !used.Contains(x.Key));
                        shape[si][sj] = nextLight.Key;
                        if (si > 0 && si < side - 1 && sj > 0 && sj < side - 1)
                            shape[nearZeroI][nearZeroJ] = nextLight.Value.First(x => !near.Contains(x));
                        used.Add(nextLight.Key);
                    }
                }
            }
        }

        return shape;
    }

    internal static string FindCoordinates(int[][] shape, int num, int i1, int j1, int i2, int j2, int i3, int j3)
    {
        var side = shape.Length;
        foreach (var curShape in GenerateTransformations(shape))
        {
            for (var cgi = 0; cgi <= 101 - side; cgi++)
            {
                for (var cgj = 0; cgj <= 101 - side; cgj++)
                {
                    var grid = new int[101][];
                    for (var gi = 0; gi < 101; gi++)
                    {
                        grid[gi] = new int[101];
                        if (gi - cgi >= 0 && gi - cgi < side)
                            curShape[gi - cgi].CopyTo(grid[gi], cgj);
                    }

                    if (grid[i1][j1] == 1 && grid[i2][j2] == 2 && grid[i3][j3] == 3)
                    {
                        for (var fi = 0; fi < 101; fi++)
                        for (var fj = 0; fj < 101; fj++)
                        {
                            if (grid[fi][fj] == num)
                            {
                                return $"{fi},{fj}";
                            }
                        }
                    }
                }
            }
        }
        return string.Empty;
    }

    private static IEnumerable<int[][]> GenerateTransformations(int[][] shape)
    {
        yield return shape;
        yield return shape = RotateCw(shape);
        yield return shape = RotateCw(shape);
        yield return shape = RotateCw(shape);
        shape = RotateCw(shape);
        yield return shape = FlipVertical(shape);
        yield return shape = RotateCw(shape);
        yield return shape = RotateCw(shape);
        yield return RotateCw(shape);
    }

    private static int[][] RotateCw(int[][] shape)
    {
        var newShape = new int[shape.Length][];
        for (var index = 0; index < shape.Length; index++)
            newShape[index] = new int[shape.Length];
        for (var i = 0; i < shape.Length; i++)
            for (var j = 0; j < shape[i].Length; j++)
                newShape[j][shape.Length - 1 - i] = shape[i][j];
        return newShape;
    }
    
    private static int[][] FlipVertical(int[][] shape)
    {
        var newShape = new int[shape.Length][];
        for (var index = 0; index < shape.Length; index++)
            newShape[index] = new int[shape.Length];
        for (var i = 0; i < shape.Length; i++)
            newShape[shape.Length - 1 - i] = [..shape[i]];
        return newShape;
    }
    
}
