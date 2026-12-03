using AdventOfCode.Extensions;

namespace AdventOfCode._2026;

public class Day3(string[] lines):IDay
{

    public long GetTotalPartA()
    {
        int col =lines[0].Length;
        int rows =lines.Length;
        long total = 0;

        for(int i=0;i<rows;i++)
        {
            for(int j=0;j<col;j++)
            {
                if(lines[i][j] == '.') continue;
                for(int k=j+1;k<col;k++)
                {
                    if(lines[i][k] == '.') continue;
                    int size=k-j;
                    if(i+size >= rows) continue;
                    if(lines[i+size][j] == '#' && lines[i+size][k] == '#')
                    {
                        total++;
                    }
                }
            }
        }
        return total;
    }

    public long GetTotalPartB()
    {
        int cols = lines[0].Length;
        int rows = lines.Length;
        bool IsCandidate(int r, int c) => r >= 0 && r < rows && c >= 0 && c < cols && lines[r][c] == '#';

        var trees = new List<(int r, int c)>();
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                if (lines[r][c] == '#') trees.Add((r, c));

        long total = 0;
        foreach (var p1 in trees)
        foreach (var p2 in trees)
        {
            int dr = p2.r - p1.r, dc = p2.c - p1.c;
            if (dc <= 0 || dr < 0) continue;
            if (IsCandidate(p1.r + dc, p1.c - dr) && IsCandidate(p2.r + dc, p2.c - dr)) total++;
        }
        return total;
    }



}
