using AdventOfCodeClient;
using Microsoft.Z3;

namespace AdventOfCode2026;

[AocDay(2026, 7)]
public class Day7 : IAocDay
{
    public AocDayResult Solve(string[] input)
    {
        var dict = new Dictionary<string, (int,int)>();
        Part1_Dfs(input, dict, "SHOVEL");
        var coord = dict["SHOVEL"];
        var result1 = $"{coord.Item1},{coord.Item2}";
        
        var coord2 = Part2_Z3(input, "X");
        var result2 = $"{coord2.Item1},{coord2.Item2}";
        
        return new AocDayResult(result1, result2);
    }

    public (int, int) Part1_Dfs(string[] input, Dictionary<string, (int,int)> dict, string loc)
    {
        if (dict.TryGetValue(loc, out var coord))
            return coord;
        var line = input.First(l => l.StartsWith(loc+" "));
        var sp = line.Split(' ');
        if (sp[2] == "between")
        {
            var first = input.First(l => l.StartsWith(sp[3]+" "));
            var sp1 = first.Split(' ');
            var coord1 = Part1_Dfs(input, dict, sp1[0]);
            var second = input.First(l => l.StartsWith(sp[5]+" "));
            var sp2 = second.Split(' ');
            var coord2 = Part1_Dfs(input, dict, sp2[0]);
            
            var di = coord2.Item1 - coord1.Item1;
            var dj = coord2.Item2 - coord1.Item2;
            var i = coord1.Item1 + di/2;
            var j = coord1.Item2 + dj/2;
            
            return dict[sp[0]] = (i, j);
        }

        if (sp[^2] == "from")
        {
            var spC = sp[2].Split(',');
            var di = int.Parse(spC[0]);
            var dj = int.Parse(spC[1]);
            var cNext = Part1_Dfs(input, dict, sp[^1]);
            return dict[sp[0]] = (cNext.Item1 + di, cNext.Item2 + dj);
        }

        if (sp[2] == "at")
        {
            var spC = sp[^1].Split(',');
            var i = int.Parse(spC[0]);
            var j = int.Parse(spC[1]);
            return dict[sp[0]] = (i, j);
        }

        return (0, 0);
    }
    
    
    private (int,int) Part2_Z3(string[] input, string loc)
    {
        using var ctx = new Context();
        using var solver = ctx.MkSolver();

        foreach (var line in input)
        {
            var sp = line.Split(' ');
            if (sp[2] == "between")
            {
                var center_x = ctx.MkRealConst(sp[0]+"_x");
                var center_y = ctx.MkRealConst(sp[0]+"_y");
                var first_x = ctx.MkRealConst(sp[3]+"_x");
                var first_y = ctx.MkRealConst(sp[3]+"_y");
                var second_x = ctx.MkRealConst(sp[5]+"_x");
                var second_y = ctx.MkRealConst(sp[5]+"_y");
                
                solver.Add(ctx.MkEq(ctx.MkMul(ctx.MkReal(2), center_x), ctx.MkAdd(first_x, second_x)));
                solver.Add(ctx.MkEq(ctx.MkMul(ctx.MkReal(2), center_y), ctx.MkAdd(first_y, second_y)));
            }

            if (sp[^2] == "from")
            {
                var spLocation = sp[2].Split(',');
                var dx = int.Parse(spLocation[0]);
                var dy = int.Parse(spLocation[1]);
                
                var to_x = ctx.MkRealConst(sp[0]+"_x");
                var to_y = ctx.MkRealConst(sp[0]+"_y");
                var from_x = ctx.MkRealConst(sp[^1]+"_x");
                var from_y = ctx.MkRealConst(sp[^1]+"_y");
                
                solver.Add(ctx.MkEq(ctx.MkAdd(from_x, ctx.MkReal(dx)), to_x));
                solver.Add(ctx.MkEq(ctx.MkAdd(from_y, ctx.MkReal(dy)), to_y));
            }
            
            if (sp[2] == "at")
            {
                var spLocation = sp[^1].Split(',');
                var x = int.Parse(spLocation[0]);
                var y = int.Parse(spLocation[1]);
                
                solver.Add(ctx.MkEq(ctx.MkRealConst(sp[0] + "_x"), ctx.MkReal(x)));
                solver.Add(ctx.MkEq(ctx.MkRealConst(sp[0] + "_y"), ctx.MkReal(y)));
            }
        }

        if (solver.Check() == Status.SATISFIABLE)
        {
            var x = solver.Model.Evaluate(ctx.MkRealConst(loc + "_x"));
            var y = solver.Model.Evaluate(ctx.MkRealConst(loc + "_y"));
            var rx = (RatNum)x;
            var ry = (RatNum)y;
            return ((int)rx.BigIntNumerator, (int)ry.BigIntNumerator);
        }
        
        return (0, 0);
    }
}
