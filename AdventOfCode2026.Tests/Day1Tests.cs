namespace AdventOfCode2026.Tests;

public class Day1Tests
{
    [Theory]
    [InlineData(new [] { 
        "57", 
        "57", 
        "55", 
        "57", 
        "76", 
        "78", 
        "57", 
        "45", 
        "43", 
        "78", 
        "43", 
        "76", 
        "43", 
        "78", 
        "57", 
        "45", 
        "57", 
        "76", 
        "43", 
        "43", 
        "76"
    }, 186276)]
    public void Part1Test(string[] input, long result)
    {
        Assert.Equal(result, new Day1().Solve(input).Part1);
    }
    
    [Theory]
    [InlineData(new [] { 
        "57", 
        "57", 
        "55", 
        "57", 
        "76", 
        "78", 
        "57", 
        "45", 
        "43", 
        "78", 
        "43", 
        "76", 
        "43", 
        "78", 
        "57", 
        "45", 
        "57", 
        "76", 
        "43", 
        "43", 
        "76"
    }, 193050)]
    public void Part2Test(string[] input, long result)
    {
        Assert.Equal(result, new Day1().Solve(input).Part2);
    }
}
