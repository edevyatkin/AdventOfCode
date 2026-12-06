namespace AdventOfCode2026.Tests;

public class Day6Tests
{
    [Theory]
    [InlineData(new [] { "7-8","6-9,8","1-4,6","5-7,6,2","9-2,4","3-1","8-3" }, 6)]
    public void Part1Test(string[] input, int result)
    {
        Assert.Equal(result, new Day6().Solve(input).Part1);
    }
    
    [Theory]
    [InlineData(new [] { "7-8","6-9,8","1-4,6","5-7,6,2","9-2,4","3-1","8-3" }, 7, 11, 20, 10, 22, 12, 20, "12,22")]
    public void Part2Test(string[] input, int num, int i1, int j1, int i2, int j2, int i3, int j3, string result)
    {
        var shape = Day6.CreateShape(input);
        Assert.Equal(result, Day6.FindCoordinates(shape, num, i1, j1, i2, j2, i3, j3));
    }
}
