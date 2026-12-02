using AOC.CSharp.Core;
using Pillsgood.AdventOfCode;

namespace AOC.CSharp.Y2026;

public class Day02 : AocFixture
{
    private const string Sequence = "oygbvr";
    private readonly int[] _input = [.. Input.Get<string>().Select(c => Sequence.IndexOf(c))];

    [Fact]
    public void Part1()
    {
        Answer.Submit(
            _input.Aggregate(0, (l, r) => l + Math.Mod(r - l, 6) + 1));
    }

    [Fact]
    public void Part2()
    {
        Answer.Submit(
            6 * _input.Length - (5 - _input.Min()));
    }
}