using AdventOfCode.Extensions;

namespace AdventOfCode._2026;

public class Day2(string[] lines):IDay
{

    public long GetTotalPartA()
    {
        string program=lines[0];
        string roygbv = "roygbv";
        string repeated = string.Concat(Enumerable.Repeat(roygbv, program.Length ));
        int cc=0;
        int repi = 0;
        for(int i=0; i<program.Length; i++)
        {
            char c = program[i];
            char repeatedChar = repeated[repi];
            if(c == repeatedChar)
            {
                cc+=6;
                repi+=6;
            }
            else while(c != repeatedChar)
            {
                cc++;
                repi++;
                repeatedChar = repeated[repi];
            }

        }
        return cc;
    }

    public long GetTotalPartB()
    {
        const string colors = "roygbv";
        var freq = new int[6];
        foreach (char ch in lines[0]) freq[colors.IndexOf(ch)]++;

        long total = 0;
        int pos = 0;
        for (int n = 0; n < lines[0].Length; n++)
        {
            for (int d = 6; d >= 1; d--)
            {
                int c = (pos + d) % 6;
                if (freq[c] == 0) continue;
                freq[c]--;
                total += d;
                pos = c;
                break;
            }
        }
        return total;
    }
}
