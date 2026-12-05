using AdventOfCodeClient;

namespace AdventOfCode2026;

[AocDay(2026, 5)]
public class Day5 : IAocDay
{
    public AocDayResult Solve(string[] input)
    {
        var buttons = input[0].Split(' ');
        var numbers = new HashSet<int> { 0 };
        
        var maxPresses = 3;
        while (maxPresses-- > 0)
            FindNumbers(buttons, numbers, false);
        var result1 = numbers.Sum();
        
        var result2 = 0;
        numbers = [0];
        while (true)
        {
            FindNumbers(buttons, numbers, true);
            var sum = numbers.Sum();
            if (sum > result2)
                result2 = sum;
            else
                break;
        }
        
        return new AocDayResult(result1, result2);
    }

    private void FindNumbers(string[] buttons, HashSet<int> numbers, bool isPartTwo)
    {
        foreach (var number in numbers.ToArray())
        {
            var microwave = new Microwave(buttons, number);
            for (var buttonNum = 0; buttonNum < microwave.ButtonsCount; buttonNum++)
            {
                microwave.Push(buttonNum);
                if (!isPartTwo || microwave.NumberOnScreen / 10000 == 0) 
                    numbers.Add(microwave.NumberOnScreen);
                microwave.Back();
            }
        }
    }
}

public class Microwave
{
    private readonly string[] _buttons;
    public int NumberOnScreen { get; private set; }
    public int ButtonsCount => _buttons.Length;
    private readonly List<int> _history;

    public Microwave(string[] buttons, int number = 0)
    {
        _buttons = buttons;
        NumberOnScreen = number;
        _history = [number];
    }

    public void Push(int buttonNum)
    {
        var button = _buttons[buttonNum].AsSpan();
        NumberOnScreen = button switch
        {
            ['[', var digit, ']'] => NumberOnScreen * 10 + (digit - '0'),
            ['[', '*', var digit, ']'] => NumberOnScreen * (digit - '0'),
            ['[', '/', var digit, ']'] => NumberOnScreen / (digit - '0'),
            ['[', var from, '-', '>', var to, ']'] => int.Parse(NumberOnScreen.ToString().Replace(from, to)),
            "[oct]" => int.Parse(Convert.ToString(NumberOnScreen, 8)),
            "[bksp]" => NumberOnScreen / 10
        };
        _history.Add(NumberOnScreen);
    }

    public void Back()
    {
        _history.RemoveAt(_history.Count - 1);
        NumberOnScreen = _history[^1];
    }
}
