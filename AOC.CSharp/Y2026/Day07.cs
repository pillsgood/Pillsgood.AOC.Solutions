using System.Collections.Immutable;
using System.Text.RegularExpressions;
using AOC.CSharp.Core;
using Pillsgood.AdventOfCode;

namespace AOC.CSharp.Y2026;

public partial class Day07 : AocFixture
{
    private readonly Dictionary<string, Func<ImmutableHashSet<string>, Option<int2>>> _input = new();

    public Day07()
    {
        foreach (var str in Input.Get<string[]>())
        {
            switch (str)
            {
                case var _ when Patterns.Constant.Match(str) is { Success: true, Groups: [_, { Value: var target }, { Value: var position }] }:
                {
                    var p = int2.Parse(position);
                    Add(target, _ => some(p));
                    break;
                }
                case var _ when Patterns.Offset.Match(str) is { Success: true, Groups: [_, { Value: var target }, { Value: var offset }, { Value: var src }] }:
                {
                    var d = int2.Parse(offset);
                    Add(target, visited => Resolve(src, visited) is Some<int2>(var s) ? some(s + d) : none);
                    Add(src, visited => Resolve(target, visited) is Some<int2>(var t) ? some(t - d) : none);
                    break;
                }
                case var _ when Patterns.Between.Match(str) is { Success: true, Groups: [_, { Value: var target }, { Value: var a }, { Value: var b }] }:
                {
                    Add(target, visited => Resolve(a, visited) is Some<int2>(var va) && Resolve(b, visited) is Some<int2>(var vb)
                        ? some((va + vb) / 2)
                        : none);
                    Add(a, visited => Resolve(target, visited) is Some<int2>(var t) && Resolve(b, visited) is Some<int2>(var vb)
                        ? some(2 * t - vb)
                        : none);
                    Add(b, visited => Resolve(target, visited) is Some<int2>(var t) && Resolve(a, visited) is Some<int2>(var va)
                        ? some(2 * t - va)
                        : none);
                    break;
                }
                default:
                    throw new ArgumentException($"Invalid input format: {str}");
            }
        }
    }

    private void Add(string key, Func<ImmutableHashSet<string>, Option<int2>> derive)
    {
        if (!_input.TryGetValue(key, out var previous))
        {
            _input[key] = derive;
            return;
        }

        _input[key] = visited => previous(visited) is Some<int2> found ? found : derive(visited);
    }

    private Option<int2> Resolve(string key, ImmutableHashSet<string> visited) =>
        visited.Contains(key) || !_input.TryGetValue(key, out var derive)
            ? none
            : derive(visited.Add(key));

    private int2 Get(string key) =>
        Resolve(key, ImmutableHashSet<string>.Empty) is Some<int2>(var position)
            ? position
            : throw new InvalidOperationException($"Cannot resolve {key}");

    [Fact]
    public void Part1()
    {
        var position = Get("SHOVEL");
        Answer.Submit($"{position.x},{position.y}");
    }

    [Fact]
    public void Part2()
    {
        var position = Get("X");
        Answer.Submit($"{position.x},{position.y}");
    }

    private static partial class Patterns
    {
        [GeneratedRegex("(?<target>.*) is at (?<position>.*)")]
        public static partial Regex Constant { get; }

        [GeneratedRegex("(?<target>.*) is (?<offset>.*) from (?<source>.*)")]
        public static partial Regex Offset { get; }

        [GeneratedRegex("(?<target>.*) is between (?<a>.*) and (?<b>.*)")]
        public static partial Regex Between { get; }
    }
}