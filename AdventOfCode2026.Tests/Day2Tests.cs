namespace AdventOfCode2026.Tests;

public class Day2Tests
{
    [Theory]
    [InlineData(new [] { "obbvb" }, 16)]
    [InlineData(new [] { "roygbv" }, 11)]
    [InlineData(new [] { "vbgyor" }, 30)]
    [InlineData(new [] { "vvvvvv" }, 35)]
    public void Part1Test(string[] input, int result)
    {
        Assert.Equal(result, new Day2().Solve(input).Part1);
    }
    
    [Theory]
    [InlineData(new [] { "rybryb" }, 32)]
    [InlineData(new [] { "vrvbvg" }, 33)]
    [InlineData(new [] { "groovyyoyo" }, 55)]
    [InlineData(new [] { "roygbvroygbvroygbv" }, 103)]
    public void Part2Test(string[] input, int result)
    {
        Assert.Equal(result, new Day2().Solve(input).Part2);
    }
}
