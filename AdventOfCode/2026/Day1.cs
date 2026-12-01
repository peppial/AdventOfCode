using AdventOfCode.Extensions;

namespace AdventOfCode._2026;

public class Day1:IDay
{
    private readonly int[] numbers;

    public Day1(string[] lines)
    {
        this.numbers = lines.Select(int.Parse).ToArray();
    }
    public long GetTotalPartA()
    {
       return numbers.GroupBy(x => x).OrderByDescending(g => g.Count()).Take(3).Aggregate(1, (acc, g) => acc * g.Key);
    }

    public long GetTotalPartB()
    {
        return numbers.GroupBy(x => x).OrderBy(g => g.Count()).Take(3).Aggregate(1, (acc, g) => acc * g.Key);
    }



}
