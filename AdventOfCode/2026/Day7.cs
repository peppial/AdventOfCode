using AdventOfCode.Extensions;

namespace AdventOfCode._2026;
record Position(int X, int Y, string b1, string b2, int xplus, int yplus, string tplus)
{
    public bool HasCoordinates => b1 == null && tplus == null;
}
public class Day7(string[] lines) : IDay
{
    Dictionary<string, Position> positions = [];
    List<(Dictionary<string, double> Coef, double X, double Y)> equations = [];
    public long GetTotalPartA()
    {
        Stack<string> s = new Stack<string>();
        s.Push("SHOVEL");
        CalculateCoordinates(s);

        Console.WriteLine($"SHOVEL coordinates: X={positions["SHOVEL"].X}, Y={positions["SHOVEL"].Y}");
        return 0;
    }

    public long GetTotalPartB()
    {
        equations.Clear();
        CalculateCoordinates(new Stack<string>());

        var pivots = new Dictionary<string, (Dictionary<string, double> Coef, double[] Rhs)>();
        foreach (var (coef, ex, ey) in equations)
        {
            var row = (Coef: new Dictionary<string, double>(coef), Rhs: new[] { ex, ey });
            foreach (var (v, p) in pivots)
                if (row.Coef.TryGetValue(v, out var k))
                    Subtract(row, p, k);

            var pivot = row.Coef.Keys.FirstOrDefault();
            if (pivot == null) continue;

            double c = row.Coef[pivot];
            foreach (var n in row.Coef.Keys.ToList()) row.Coef[n] /= c;
            row.Rhs[0] /= c;
            row.Rhs[1] /= c;

            foreach (var p in pivots.Values)
                if (p.Coef.TryGetValue(pivot, out var k))
                    Subtract(p, row, k);
            pivots[pivot] = row;
        }

        var x = pivots["X"];
        Console.WriteLine($"X coordinates: X={Math.Round(x.Rhs[0])}, Y={Math.Round(x.Rhs[1])}");
        return 0;
    }

    private static void Subtract((Dictionary<string, double> Coef, double[] Rhs) target, (Dictionary<string, double> Coef, double[] Rhs) source, double k)
    {
        foreach (var (n, v) in source.Coef)
        {
            target.Coef[n] = target.Coef.GetValueOrDefault(n) - k * v;
            if (Math.Abs(target.Coef[n]) < 1e-9) target.Coef.Remove(n);
        }
        target.Rhs[0] -= k * source.Rhs[0];
        target.Rhs[1] -= k * source.Rhs[1];
    }

    private void CalculateCoordinates(Stack<string> s)
    {

        foreach (var line in lines)
        {
            if(line.Contains(" is at "))
            {
                var parts = line.Split(" is at ");
                var name = parts[0];
                var coords = parts[1].Trim('(', ')').Split(',');
                positions[name] = new Position(int.Parse(coords[0]), int.Parse(coords[1]), null, null, 0, 0, null);
                equations.Add((new() { [name] = 1 }, int.Parse(coords[0]), int.Parse(coords[1])));
            }
            else if(line.Contains("is between"))
            {
                var parts = line.Split("is between");
                var name = parts[0].Trim();
                var unresolved = parts[1].Split("and");
                var b1 = unresolved[0].Trim();
                var b2 = unresolved[1].Trim();
                positions[name] = new Position(0, 0, b1, b2, 0, 0, null);
                var between = new Dictionary<string, double> { [name] = 2 };
                between[b1] = between.GetValueOrDefault(b1) - 1;
                between[b2] = between.GetValueOrDefault(b2) - 1;
                equations.Add((between, 0, 0));
            }
            else
            {
                var parts = line.Split("is");
                var name = parts[0].Trim();
                var right = parts[1].Split("from");
                var tplus = right[1].Trim();
                var rp=right[0].Split(',');
                var xplus = int.Parse(rp[0]);
                var yplus = int.Parse(rp[1]);
                positions[name] = new Position(0, 0,null, null, xplus, yplus, tplus);
                equations.Add((new() { [name] = 1, [tplus] = -1 }, xplus, yplus));
            }

        }
        while(s.Count > 0)
        {
            var current = s.Pop();
            var pos = positions[current];
            if(pos.b1 != null)
            {
                var b1pos = positions[pos.b1];
                var b2pos = positions[pos.b2];

                if(b1pos.HasCoordinates && b2pos.HasCoordinates)
                {

                    positions[current] = new Position((b1pos.X + b2pos.X) / 2, (b1pos.Y + b2pos.Y) / 2, null, null, 0, 0, null);
                }
                else
                {
                    s.Push(current);
                    s.Push(pos.b1);
                    s.Push(pos.b2);
                }
            }
            if(pos.tplus != null && positions.ContainsKey(pos.tplus))
            {
                var tpos = positions[pos.tplus];
                if(tpos.HasCoordinates)
                {
                    positions[current] = new Position(tpos.X + pos.xplus, tpos.Y + pos.yplus, null, null, 0, 0, null);
                }
                else
                {
                    s.Push(current);
                    s.Push(pos.tplus);
                }
            }
        }
    }
}
