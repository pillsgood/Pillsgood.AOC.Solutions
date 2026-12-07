using AOC.CSharp.Core;
using Pillsgood.AdventOfCode;
using Xunit.Internal;

namespace AOC.CSharp.Y2026;

public class Day06 : AocFixture
{
    private record struct Instruction(int Source, List<int> Connections);

    private readonly Dictionary<int, HashSet<int>> _input;

    public Day06()
    {
        var instructions = Input.Get<string[]>()
            .Choose(str => str.Split("-") switch
            {
                [var src, var r] when r.Split(",") is var connections =>
                    some(new Instruction(int.Parse(src), [.. connections.Select(int.Parse)])),
                _ => none
            });

        _input = new Dictionary<int, HashSet<int>>();
        foreach (var instruction in instructions)
        {
            _input.GetOrAdd(instruction.Source, _ => []).AddRange(instruction.Connections);
            foreach (var connection in instruction.Connections)
            {
                _input.GetOrAdd(connection, _ => []).Add(instruction.Source);
            }
        }
    }


    [Fact]
    public void Part1()
    {
        var current = _input.First(x => x.Value.Count == 2).Key;
        for (var i = 0; i < (Math.Sqrt(_input.Count) - 1) / 2; i++)
        {
            var neighbors = _input[current];
            var next = neighbors.Select(IEnumerable<int> (p) => _input[p])
                .Aggregate(Enumerable.Intersect)
                .First(id => id != current);

            _input[next].ExceptWith(neighbors);
            current = next;
        }

        Answer.Submit(current);
    }

    [Fact]
    public void Part2()
    {
        var length = (int)Math.Sqrt(_input.Count);
        var positions = new int2?[_input.Max(x => x.Key) + 1];
        Span<int> row = stackalloc int[length];

        row[0] = _input.First(x => x.Value.Count == 2).Key;
        positions[row[0]] = new int2(0, 0);
        for (var i = 1; i < length; i++)
        {
            row[i] = _input[row[i - 1]].First(p => _input[p].Count < 4 && positions[p] is null);
            positions[row[i]] = new int2(i, 0);
        }

        for (var j = 1; j < length; j++)
        for (var i = 0; i < length; i++)
        {
            row[i] = _input[row[i]].Single(p => positions[p] is null);
            positions[row[i]] = new int2(i, j);
        }

        var knownCoordinates = new Dictionary<int, int2> { [1] = new(47, 30), [2] = new(29, 59), [3] = new(56, 35) };
        const int targetId = 2026;

        Func<int2, int2>[] symmetries =
        [
            p => p,
            p => new int2(-p.y, p.x),
            p => -p,
            p => new int2(p.y, -p.x),
            p => new int2(-p.x, p.y),
            p => new int2(p.y, p.x),
            p => new int2(p.x, -p.y),
            p => new int2(-p.y, -p.x)
        ];

        int2 Local(int id) => positions[id] ?? throw new InvalidOperationException();

        var (anchorId, anchor) = knownCoordinates.First();
        var (symmetry, offset) = symmetries
            .Select(f => (f, offset: anchor - f(Local(anchorId))))
            .Single(t => knownCoordinates.All(k => t.f(Local(k.Key)) + t.offset == k.Value));

        var computedPosition = symmetry(Local(targetId)) + offset;
        Answer.Submit($"{computedPosition.x},{computedPosition.y}");
    }
}