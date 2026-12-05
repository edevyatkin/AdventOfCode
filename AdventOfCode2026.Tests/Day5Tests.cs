namespace AdventOfCode2026.Tests;

public class Day5Tests
{
    [Theory]
    [InlineData(new [] { "[9] [*9] [/2] [1->9] [oct] [bksp]" }, 4268)]
    public void Part1Test(string[] input, int result)
    {
        Assert.Equal(result, new Day5().Solve(input).Part1);
    }
    
    [Theory]
    [InlineData(new [] { "[9] [*9] [/2] [1->9] [oct] [bksp]" }, 35332647)]
    public void Part2Test(string[] input, int result)
    {
        Assert.Equal(result, new Day5().Solve(input).Part2);
    }
}
