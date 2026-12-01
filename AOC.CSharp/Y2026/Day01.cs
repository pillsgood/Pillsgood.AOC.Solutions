using Pillsgood.AdventOfCode;

namespace AOC.CSharp.Y2026;

public class Day01 : AocFixture
{
    private readonly long[] _input = Input.Get<long[]>();

    [Fact]
    public void Part1()
    {
        var aggregate = _input.CountBy(x => x)
            .OrderByDescending(x => x.Value)
            .Select(x => x.Key)
            .Take(3)
            .Aggregate((x, y) => x * y);

        Answer.Submit(aggregate);
    }

    [Fact]
    public void Part2()
    {
        var aggregate = _input.CountBy(x => x)
            .OrderBy(x => x.Value)
            .Select(x => x.Key)
            .Take(3)
            .Aggregate((x, y) => x * y);

        Answer.Submit(aggregate);
    }
}