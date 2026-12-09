using System.Text.RegularExpressions;
using AOC.CSharp.Core;
using Pillsgood.AdventOfCode;

namespace AOC.CSharp.Y2026;

public partial class Day08 : AocFixture
{
    private readonly (string seed, int start, int length) _input = Input.Get<string>()
        .MatchWith(InputPattern, match => match switch
        {
            { Groups: [_, { Value: var seed }, { Value: var start }, { Value: var length }] } => (seed, int.Parse(start), int.Parse(length)),
            _ => throw new ArgumentException("Invalid input")
        });

    [Fact]
    public void Part1()
    {
        var password = Solve(_input.seed, _input.start - 1, _input.length);
        Answer.Submit(password);
    }

    [Fact]
    public void Part2()
    {
        var password = Solve(_input.seed, _input.start + 100000000000000 - 1, _input.length);
        Answer.Submit(password);
    }

    private static string Solve(string seed, long start, int length) =>
        string.Create(length, (seed, start), static (span, state) =>
        {
            for (var i = 0; i < span.Length; i++)
            {
                var position = state.start + i;
                while (position >= state.seed.Length)
                {
                    var offset = position - state.seed.Length;
                    var step = (long)((Math.Sqrt(8.0 * offset + 1) - 1) / 2);
                    position = 2 * step - (offset - step * (step + 1) / 2);
                }

                span[i] = state.seed[(int)position];
            }
        });

    [GeneratedRegex(@"Seed: (\w+).*start: (\d+).*length: (\d+)", RegexOptions.Singleline)]
    private static partial Regex InputPattern { get; }
}