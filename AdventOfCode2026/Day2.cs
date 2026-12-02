using AdventOfCodeClient;

namespace AdventOfCode2026;

[AocDay(2026, 2)]
public class Day2 : IAocDay
{
    public AocDayResult Solve(string[] input)
    {
        var pr = input[0];
        var posPr = 0;
        var wp = "roygbv";
        var posWp = 0;
        var init = false;

        var result1 = 0;
        while (true)
        {
            if (pr[posPr] == wp[posWp])
            {
                if (init)
                    posPr++;
                if (posPr == pr.Length) break;
            }
            init = true;
            posWp = (posWp + 1) % 6;
            result1++;
        }

        var result2 = 0;
        var counts = new Dictionary<char, int>();
        posWp = 0;
        var elapsedWp = pr.Length;
        foreach (var c in pr)
            counts[c] = counts.GetValueOrDefault(c, 0) + 1;
        while (elapsedWp > 0)
        {
            for (var diff = 6; diff >= 1; diff--)
            {
                var posNextWp = (posWp + diff) % 6;
                if (counts.GetValueOrDefault(wp[posNextWp]) > 0)
                {
                    counts[wp[posNextWp]]--;
                    elapsedWp--;
                    result2 += diff;
                    posWp = posNextWp;
                    break;
                }
            }
        }
        
        return new AocDayResult(result1, result2);
    }
}
