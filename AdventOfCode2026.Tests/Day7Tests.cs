namespace AdventOfCode2026.Tests;

public class Day7Tests
{
    [Theory]
    [InlineData(new [] { "A is at 10606,13707","B is +17,-161 from A","C is -91,+60 from D","E is at 10379,13888","G is +0,-0 from H","SHOVEL is between F and C","F is at 9960,13817","D is between E and B" }, "10185,13797")]
    public void Part1Test(string[] input, string result)
    {
        var dict = new Dictionary<string, (int,int)>();
        new Day7().Part1_Dfs(input, dict, "SHOVEL");
        var coord = dict["SHOVEL"];
        Assert.Equal(result, $"{coord.Item1},{coord.Item2}");
    }
}
