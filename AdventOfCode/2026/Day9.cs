using AdventOfCode.Extensions;

namespace AdventOfCode._2026;

public class Day9 : IDay
{
    [Flags]
    enum Positions
    {
        Top = 1,
        Bottom = 2,
        Left = 4,
        Right = 8,
      }
    char[,] grid;
    char[,] grid1;
    int rows;
    int cols;
    public Day9(string[] lines)
    {
        rows = lines.Length;
        cols = lines[0].Length;
        grid = new char[rows, cols];
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                grid[r, c] = lines[r][c];
        grid1 = (char[,])grid.Clone();
    }
    public long GetTotalPartA()
    {

        while(true)
        {
            bool changed = false;
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    if (grid[r, c] == '.')
                    {
                        grid1[r, c] = GetNextChar(r, c);
                        if (grid1[r, c] != grid[r, c])
                            changed = true;
                    }
            if (!changed)
                break;
            grid= (char[,])grid1.Clone();
        }
        long total = 0;
        for (int r = 0; r < grid.GetLength(0); r++)
        {
            for (int c = 0; c < grid.GetLength(1); c++)
            {
                Console.Write(grid[r, c]);
                total += grid[r, c] switch { '|' => 2, '-' => 3, 'F' => 5, '7' => 7, 'L' => 11, 'J' => 13, _ => 0 } * GetFactor(r, c);
            }
            Console.WriteLine();
        }
        return total;
    }
    private int GetFactor(int r, int c)=>1+r+c*1000;
    private static Positions Connects(char ch) => ch switch
    {
        '|' => Positions.Top | Positions.Bottom,
        '-' => Positions.Left | Positions.Right,
        'F' => Positions.Bottom | Positions.Right,
        '7' => Positions.Bottom | Positions.Left,
        'L' => Positions.Top | Positions.Right,
        'J' => Positions.Top | Positions.Left,
        _ => 0
    };
    private bool Blocked(int r, int c, Positions back) =>
        r < 0 || r >= rows || c < 0 || c >= cols || (grid[r, c] != '.' && !Connects(grid[r, c]).HasFlag(back));
    private bool Required(int r, int c, Positions back) =>
        r >= 0 && r < rows && c >= 0 && c < cols && Connects(grid[r, c]).HasFlag(back);
    private char GetNextChar(int r, int c)
    {
        Positions pos = 0, req = 0;
        if (Blocked(r-1, c, Positions.Bottom)) pos |= Positions.Top;
        if (Blocked(r+1, c, Positions.Top)) pos |= Positions.Bottom;
        if (Blocked(r, c-1, Positions.Right)) pos |= Positions.Left;
        if (Blocked(r, c+1, Positions.Left)) pos |= Positions.Right;
        if (Required(r-1, c, Positions.Bottom)) req |= Positions.Top;
        if (Required(r+1, c, Positions.Top)) req |= Positions.Bottom;
        if (Required(r, c-1, Positions.Right)) req |= Positions.Left;
        if (Required(r, c+1, Positions.Left)) req |= Positions.Right;
        var open = System.Numerics.BitOperations.PopCount((uint)req) == 2 ? req : ~pos & (Positions)15;
        var ch = open switch
        {
            Positions.Top |Positions.Bottom => '|',
            Positions.Left | Positions.Right => '-',
            Positions.Bottom | Positions.Right => 'F',
            Positions.Bottom | Positions.Left => '7',
            Positions.Top | Positions.Right => 'L',
            Positions.Top | Positions.Left => 'J',
            _ => '.'
        };
        return ch;
    }
    int[] state, end;
    int[][] cellEdges;
    (int A, int B)[] edgeCells;
    int linksOn, tileCount;
    Queue<int> queue = new();

    public long GetTotalPartB()
    {
        int n = rows * cols;
        state = new int[2 * n];
        Array.Fill(state, -1);
        edgeCells = new (int, int)[2 * n];
        cellEdges = new int[n][];
        end = Enumerable.Range(0, n).ToArray();
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                int id = r * cols + c;
                cellEdges[id] = [r > 0 ? n + id - cols : -1, r < rows - 1 ? n + id : -1, c > 0 ? id - 1 : -1, c < cols - 1 ? id : -1];
                if (c < cols - 1) edgeCells[id] = (id, id + 1); else state[id] = 0;
                if (r < rows - 1) edgeCells[n + id] = (id, id + cols); else state[n + id] = 0;
                if (grid[r, c] != '#') tileCount++;
            }

        Positions[] sides = [Positions.Top, Positions.Bottom, Positions.Left, Positions.Right];
        for (int id = 0; id < n; id++)
        {
            char ch = grid[id / cols, id % cols];
            if (ch == '.') continue;
            for (int d = 0; d < 4; d++)
            {
                int e = cellEdges[id][d];
                bool on = Connects(ch).HasFlag(sides[d]);
                if (e == -1) { if (on) return -1; continue; }
                if (!Set(e, on ? 1 : 0)) return -1;
            }
        }
        if (!Solve()) return -1;

        long total = 0;
        for (int id = 0; id < n; id++)
        {
            if (grid[id / cols, id % cols] == '#') continue;
            Positions p = 0;
            for (int d = 0; d < 4; d++)
                if (cellEdges[id][d] != -1 && state[cellEdges[id][d]] == 1) p |= sides[d];
            char ch = "|-F7LJ".First(x => Connects(x) == p);
            total += ch switch { '|' => 2, '-' => 3, 'F' => 5, '7' => 7, 'L' => 11, 'J' => 13, _ => 0 } * GetFactor(id / cols, id % cols);
        }
        return total;
    }

    private bool Set(int e, int value)
    {
        if (state[e] == value) return true;
        if (state[e] != -1) return false;
        var (a, b) = edgeCells[e];
        if (value == 1)
        {
            if (end[a] == b && linksOn + 1 != tileCount) return false;
            int ea = end[a], eb = end[b];
            end[ea] = eb;
            end[eb] = ea;
            linksOn++;
        }
        state[e] = value;
        queue.Enqueue(a);
        queue.Enqueue(b);
        return true;
    }

    private bool Propagate()
    {
        while (queue.Count > 0)
        {
            int id = queue.Dequeue();
            if (grid[id / cols, id % cols] == '#') continue;
            int on = 0, unknown = 0;
            foreach (int e in cellEdges[id])
                if (e != -1) { if (state[e] == 1) on++; else if (state[e] == -1) unknown++; }
            if (on > 2 || on + unknown < 2) return false;
            if (unknown == 0) continue;
            int fill = on == 2 ? 0 : on + unknown == 2 ? 1 : -1;
            if (fill == -1) continue;
            foreach (int e in cellEdges[id])
                if (e != -1 && state[e] == -1 && !Set(e, fill)) return false;
        }
        return true;
    }

    private bool Solve()
    {
        if (!Propagate()) return false;
        int pick = Array.IndexOf(state, -1);
        if (pick == -1) return linksOn == tileCount;

        foreach (int value in new[] { 1, 0 })
        {
            var (savedState, savedEnd, savedOn) = ((int[])state.Clone(), (int[])end.Clone(), linksOn);
            queue.Clear();
            if (Set(pick, value) && Solve()) return true;
            (state, end, linksOn) = (savedState, savedEnd, savedOn);
        }
        return false;
    }
}
