using System.Text;
using AdventOfCode.Extensions;

namespace AdventOfCode._2026;

public class Day4(string[] lines):IDay
{

    public long GetTotalPartA()
    {
        long count = 0;
        foreach (string line in lines)
            count += SmallestPeriod(line);
        return count;
    }
    public long GetTotalPartB()
    {
        StringBuilder sb = new StringBuilder();
        foreach (string l in lines)
            sb.Append(l);
        string line=sb.ToString();
        return SmallestPeriod(line);
    }
    private static int SmallestPeriod(string line)
    {
        for (int i = 1; i < line.Length; i++)
        {
            bool valid = true;
            for (int j = 0; j < i && valid; j++)
            {
                char symbol = '?';
                for (int k = j; k < line.Length; k += i)
                {
                    if (line[k] == '?') continue;
                    if (symbol == '?') symbol = line[k];
                    else if (line[k] != symbol)
                    {
                        valid = false; break;
                    }
                }
            }
            if (valid) return i;
        }
        return line.Length;
    }





}
