using AOC.CSharp.Core;
using Pillsgood.AdventOfCode;

namespace AOC.CSharp.Y2026;

public class Day03 : AocFixture
{
    private readonly HashSet<int2> _input =
    [
        .. Input.Get<string[]>()
            .SelectMany((str, j) => str.Choose((c, i) => c switch
            {
                '#' => some(new int2(i, j)),
                _ => none
            }))
    ];

    [Fact]
    public void Part1()
    {
        Answer.Submit(
            _input.Sum(p => _input.Count(q =>
            {
                var d = q - p;
                var r = new int2(0, d.x);
                return d is { x: > 0, y: 0 } && _input.Contains(p + r) && _input.Contains(q + r);
            })));
    }

    [Fact]
    public void Part2()
    {
        Answer.Submit(
            _input.Sum(p => _input.Count(q =>
            {
                var d = q - p;
                var r = new int2(-d.y, d.x);
                return d is { x: > 0, y: >= 0 } && _input.Contains(p + r) && _input.Contains(q + r);
            })));
    }
}