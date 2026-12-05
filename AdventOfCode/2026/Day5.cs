using AdventOfCode.Extensions;

namespace AdventOfCode._2026;

public class Day5(string[] lines):IDay
{
    HashSet<long> numbers = [];
    string[] buttons = [];
    public long GetTotalPartA()
    {
        string line = lines[0];
        buttons = line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(p => p.Trim('[', ']')).ToArray();
        int len = buttons.Length;
        int max=3;
        for(int i = 1; i <= max; i++)
            Backtrack(new List<int>(), i, len);
        return numbers.Sum();
    }
    private void Backtrack(List<int> list, int count, int len)
    {
        if(list.Count == count)
        {
            Calculate(list);
            return;
        }
        for(int i = 0; i < len; i++)
        {
            list.Add(i);
            Backtrack(list, count, len);
            list.RemoveAt(list.Count - 1);

        }
    }
     public long GetTotalPartB()
    {
        string line = lines[0];
        buttons = line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(p => p.Trim('[', ']')).ToArray();
        HashSet<long> seen = [0];
        Queue<long> queue = new([0]);
        while (queue.Count > 0)
        {
            long value = queue.Dequeue();
            foreach (string button in buttons)
            {
                long next = Press(value, button);
                if (next.ToString().Length > 4)
                    continue;
                if (seen.Add(next))
                    queue.Enqueue(next);
            }
        }
        return seen.Sum();
    }
    private void Calculate(List<int> list)
    {
        long value = 0;
        foreach (int i in list)
        {
                value = Press(value, buttons[i]);
        }

        numbers.Add(value);
    }

    private static long Press(long value, string button)
    {
        if (button == "oct")
            return long.Parse(Convert.ToString(value, 8));
        if (button == "bksp")
            return value / 10;
        if (button.StartsWith('*'))
            return value * long.Parse(button[1..]);
        if (button.StartsWith('/'))
            return value / long.Parse(button[1..]);
        if (button.Contains("->"))
        {
            string[] ab = button.Split("->");
            return long.Parse(value.ToString().Replace(ab[0], ab[1]));
        }
        return value == 0 ? long.Parse(button) : long.Parse(value + button);
    }





}
