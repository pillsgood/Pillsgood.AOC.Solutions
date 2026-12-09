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
        var size = _input.start + _input.length - 1;
        Span<char> buffer = stackalloc char[size];
        _input.seed.CopyTo(buffer);
        buffer[^1] = (char)0;

        for (int i = 0; buffer[^1] == 0; i++)
        {
            var src = buffer[i .. (2 * i + 1)];
            var dst = buffer[(_input.seed.Length + i * (i + 1) / 2)..];
            src.Reverse();
            src[..Math.Min(src.Length, dst.Length)].CopyTo(dst);
            src.Reverse();
        }

        Answer.Submit(buffer[^_input.length..].ToString());
    }

    [Fact]
    public void Part2()
    {
        var length = _input.length;
        var state = (_input.seed, start: _input.start + 100000000000000 - 1);

        var password = string.Create(length, state, static (span, state) =>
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

        Answer.Submit(password);
    }

    [GeneratedRegex(@"Seed: (\w+).*start: (\d+).*length: (\d+)", RegexOptions.Singleline)]
    private static partial Regex InputPattern { get; }
}