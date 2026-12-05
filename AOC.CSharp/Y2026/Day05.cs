using AOC.CSharp.Core;
using Pillsgood.AdventOfCode;

namespace AOC.CSharp.Y2026;

public class Day05 : AocFixture
{
    private readonly Func<long, long>[] _input =
    [
        .. Input.Get<string>()
            .Split(" ", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(str => str.Trim('[', ']'))
            .Select(Func<long, long> (str) => str switch
            {
                "oct" => x => long.Parse(Convert.ToString(x, 8)),
                "bksp" => x => x / 10,
                [var c] => x => x * 10 + (c - '0'),
                ['*', var c] => x => x * (c - '0'),
                ['/', var c] => x => x / (c - '0'),
                [var a, .., var b] => x => long.Parse($"{x}".Replace(a, b)),
                _ => throw new ArgumentException("Invalid input")
            })
    ];

    [Fact]
    public void Part1()
    {
        var set = new HashSet<long> { 0 };
        var queue = new Queue<(long n, int depth)>([(0, 0)]);

        while (queue.TryDequeue(out var item))
        {
            if (item.depth == 3) continue;
            _input.Choose(f => f(item.n) is var x && set.Add(x) ? some(x) : none)
                .ForEach(x => queue.Enqueue((x, item.depth + 1)));
        }

        Answer.Submit(set.Sum());
    }

    [Fact]
    public void Part2()
    {
        var set = new HashSet<long> { 0 };
        var queue = new Queue<long>([0]);

        while (queue.TryDequeue(out var n))
        {
            _input.Choose(f => f(n) is var x and >= 0 and <= 9999 && set.Add(x) ? some(x) : none)
                .ForEach(queue.Enqueue);
        }

        Answer.Submit(set.Sum());
    }
}