using AdventOfCodeClient;

namespace AdventOfCode2026;

[AocDay(2026, 3)]
public class Day3 : IAocDay
{
    public AocDayResult Solve(string[] input)
    {
        var width = input[0].Length;
        var height = input.Length;
        var result1 = 0;
        var result2 = 0;
        
        for (var i = 0; i < height; i++)
        {
            for (var j = 0; j < width; j++)
            {
                var diff = 1;
                while (true)
                {
                    var (ni, nj)  = (i + diff, j + diff);
                    if (ni >= height || nj >= width) break;
                    for (var d = 0; d < diff; d++)
                    {
                        if (input[i][j + d] == '#' && input[i + d][j + diff] == '#' &&
                            input[i + diff][j + diff - d] == '#' && input[i + diff - d][j] == '#')
                        {
                            if (d == 0) 
                                result1++;
                            result2++;
                        }
                    }
                    diff++;
                }
            }
        }
        
        return new AocDayResult(result1, result2);
    }
}
