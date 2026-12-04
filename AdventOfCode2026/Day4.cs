using AdventOfCodeClient;

namespace AdventOfCode2026;

[AocDay(2026, 4)]
public class Day4 : IAocDay
{
    public AocDayResult Solve(string[] input)
    {
        var result1 = input.Sum(FindMinPatternLength);
        var result2 = FindMinPatternLength(string.Join("", input));
        
        return new AocDayResult(result1, result2);
    }

    private static int FindMinPatternLength(string barcode)
    {
        const string colors = "roygbv";
        var result = 0;
        for (var chunkLen = 1; chunkLen <= barcode.Length; chunkLen++)
        {
            var common = new char[chunkLen];
            var incorrect = false;
            foreach (var chunk in barcode.Chunk(chunkLen))
            {
                for (var ix = 0; ix < chunk.Length; ix++)
                {
                    if (colors.Contains(chunk[ix]) && common[ix] != 0 && common[ix] != chunk[ix])
                    {
                        incorrect = true;
                        break;
                    }
                    if (chunk[ix] != '?')
                    {
                        common[ix] = chunk[ix];
                    }
                }
                if (incorrect) break;
            }
            if (!incorrect)
            {
                result = chunkLen;
                break;
            }
        }
        
        return result;
    }
}
