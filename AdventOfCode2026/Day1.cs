using AdventOfCodeClient;

namespace AdventOfCode2026;

[AocDay(2026,1)]
public class Day1 : IAocDay
{
    public AocDayResult Solve(string[] input)
    {
        var lst = input.Select(int.Parse).ToList();
        var counts = new Dictionary<int, int>();
        foreach (var id in lst)
            counts[id] = counts.GetValueOrDefault(id, 0) + 1;
        var sortedByCounts = counts.Select(p => (p.Value, p.Key))
            .OrderByDescending(pair => pair.Value).ToList();      
        var result1 = sortedByCounts[..3].Aggregate(1L, (a, b) => a * b.Key);
        var result2 = sortedByCounts[^3..].Aggregate(1L, (a, b) => a * b.Key);
        return new AocDayResult(result1, result2);
    }
}
