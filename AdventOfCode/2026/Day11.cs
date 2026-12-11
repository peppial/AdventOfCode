using AdventOfCode.Extensions;

namespace AdventOfCode._2026;

public class Day11(string[] lines) : IDay
{
    public long GetTotalPartA()
    {
        return Calclulate(2026);
    }
    private long Calclulate(long acc)
    {
        foreach(var line in lines)
        {
            string[] parts = line.Split(' ', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            if(parts.Length >5)
            {
                if(parts[7] == "<")
                {
                    if(acc>=long.Parse(parts[8]))
                    {
                       continue;
                    }
                }
                else
                {
                    if(acc<=long.Parse(parts[8]))
                    {
                        continue;
                    }
                }
            }
            if(parts[3] == "+") acc+=long.Parse(parts[4]);
            else if(parts[3] == "-") acc=long.Parse(parts[2])-acc;

        }
        return acc;
    }

    public long GetTotalPartB()
    {
       return 0;
    }
}
