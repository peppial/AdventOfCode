using AdventOfCode.Extensions;

namespace AdventOfCode._2026;

public class Day6 : IDay
{
    private readonly Dictionary<int,HashSet<int>> _graph = [];
    private readonly Dictionary<int,HashSet<int>> _original;

    public Day6(string[] lines)
    {
        foreach(string line in lines)
        {
            var parts =line.Split(new char[] {',', '-'}).Select(m => int.Parse(m)).ToArray();
            foreach(var part in parts[1..])
            {
                if(!_graph.ContainsKey(parts[0]))
                    _graph[parts[0]] = [];
                _graph[parts[0]].Add(part);

                if(!_graph.ContainsKey(part))
                    _graph[part] = [];
                _graph[part].Add(parts[0]);
            }

        }
        _original = _graph.ToDictionary(k => k.Key, k => new HashSet<int>(k.Value));
    }
    public long GetTotalPartA()
    {
        while(_graph.Count>1)
        {
            var ordered=_graph.Where(k => k.Value.Count<3).ToArray();

            for(int i = 0; i < ordered.Length; i++)
            {
                var kvp = ordered[i];
                foreach(var neighbor in kvp.Value)
                {
                    _graph[neighbor].Remove(kvp.Key);
                }
                _graph.Remove(kvp.Key);
                if(_graph.Count == 1)
                    return _graph.Keys.First();
            }
        }
        return 0;
    }

    long IDay.GetTotalPartB() => 0;

    public string GetTotalPartB()
    {
        var corners = _original.Where(k => k.Value.Count == 2).Select(k => k.Key).ToList();
        var fromA = Distances(corners[0]);
        int b = corners.Skip(1).MinBy(c => fromA[c]);
        var fromB = Distances(b);
        int side = fromA[b];

        (int X, int Y) Local(int id) => ((fromA[id] - fromB[id] + side) / 2, (fromA[id] + fromB[id] - side) / 2);

        (int X, int Y)[] targets = [(47, 30), (29, 59), (56, 35)];
        Func<(int X, int Y), (int X, int Y)>[] orientations =
        [
            p => (p.X, p.Y), p => (-p.Y, p.X), p => (-p.X, -p.Y), p => (p.Y, -p.X),
            p => (-p.X, p.Y), p => (p.Y, p.X), p => (p.X, -p.Y), p => (-p.Y, -p.X),
        ];
        foreach (var orient in orientations)
        {
            var offsets = Enumerable.Range(1, 3)
                .Select(id => (X: targets[id - 1].X - orient(Local(id)).X, Y: targets[id - 1].Y - orient(Local(id)).Y))
                .Distinct().ToList();
            if (offsets.Count != 1) continue;

            var p = orient(Local(2026));
            return $"{p.X + offsets[0].X},{p.Y + offsets[0].Y}";
        }
        return "";
    }

    private Dictionary<int, int> Distances(int start)
    {
        var dist = new Dictionary<int, int> { [start] = 0 };
        var queue = new Queue<int>([start]);
        while (queue.Count > 0)
        {
            int current = queue.Dequeue();
            foreach (int next in _original[current])
                if (dist.TryAdd(next, dist[current] + 1))
                    queue.Enqueue(next);
        }
        return dist;
    }
}
