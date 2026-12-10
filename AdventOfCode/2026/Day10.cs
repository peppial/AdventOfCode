using AdventOfCode.Extensions;

namespace AdventOfCode._2026;

public class Day10 : IDay
{
    string[][] grids;
    record Position(int Row, int Col, int Operations);
    public Day10(string[] lines)
    {
        grids = string.Join("\n", lines)
        .Split("\n\n", StringSplitOptions.RemoveEmptyEntries)
        .Select(block => block.Split('\n'))
        .ToArray();
    }
    public long GetTotalPartA()
    {
        long s=0;
        long m=1;
        for (int i = 0; i < grids.Length; i++)
        {
            var grid = grids[i];
            int row = grid.Length-2;
            for(int j = 0; j < grid[0].Length-1; j++)
            {
                if(grid[row][j] == 'S')
                {
                    s+=GetFactor(grid, new Position(row, j, 0));
                }
            }
            m*=s;
            s=0;
        }
        return m;
    }
    private long GetFactor(string[] grid, Position pos)
    {
        HashSet<(int, int)> visited = new HashSet<(int, int)>();

        PriorityQueue<Position, int> pq = new PriorityQueue<Position, int>();
        pq.Enqueue(pos, 0);
        visited.Add((pos.Row, pos.Col));
        while(pq.Count > 0)
        {
            var current = pq.Dequeue();
            pos = new Position(current.Row, current.Col, current.Operations);
            if(grid[pos.Row][pos.Col] == '@')
                return current.Operations;
            var directions = new (int, int)[] { (0, 1), (1, 0), (0, -1), (-1, 0) };
            foreach (var (dr, dc) in directions)
            {
                int newRow = pos.Row + dr;
                int newCol = pos.Col + dc;
                if (newRow >= 0 && newRow < grid.Length && newCol >= 0 && newCol < grid[0].Length && !visited.Contains((newRow, newCol)))
                {
                    if(grid[newRow][newCol] == '@')
                    {
                        return pos.Operations + 1;
                    }
                    if(grid[newRow][newCol] == '.')
                    {
                        visited.Add((newRow, newCol));
                        pq.Enqueue(new Position(newRow, newCol, pos.Operations + 1), pos.Operations + 1);
                    }
                }
            }
        }
        return 0;
    }

    public long GetTotalPartB()
    {
        return 0;
    }

}
