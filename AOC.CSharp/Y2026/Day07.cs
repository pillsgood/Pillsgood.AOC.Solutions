using System.Text.RegularExpressions;
using Pillsgood.AdventOfCode;

namespace AOC.CSharp.Y2026;

public partial class Day07 : AocFixture
{
    private record struct Term(string Variable, double Coefficient);

    private record Equation(Term[] Terms, int2 Rhs);

    private readonly Equation[] _input =
    [
        .. Input.Get<string[]>()
            .Select(str => str switch
            {
                _ when Patterns.Constant.Match(str) is { Success: true, Groups: [_, { Value: var t }, { Value: var p }] }
                    => new Equation([new Term(t, 1)], int2.Parse(p)),
                _ when Patterns.Offset.Match(str) is { Success: true, Groups: [_, { Value: var t }, { Value: var d }, { Value: var s }] }
                    => new Equation([new Term(t, 1), new Term(s, -1)], int2.Parse(d)),
                _ when Patterns.Between.Match(str) is { Success: true, Groups: [_, { Value: var t }, { Value: var a }, { Value: var b }] }
                    => new Equation([new Term(t, 2), new Term(a, -1), new Term(b, -1)], default),
                _ => throw new ArgumentException($"Invalid input: {str}")
            })
    ];

    [Fact]
    public void Part1()
    {
        var position = Solve("SHOVEL");
        Answer.Submit($"{position.x},{position.y}");
    }

    [Fact]
    public void Part2()
    {
        var position = Solve("X");
        Answer.Submit($"{position.x},{position.y}");
    }

    private int2 Solve(string target)
    {
        const double tolerance = 1e-9;
        var columns = _input
            .SelectMany(e => e.Terms, (_, term) => term.Variable)
            .Distinct()
            .Index()
            .ToDictionary(x => x.Item, x => x.Index);

        var n = columns.Count;

        List<double[]> pending =
        [
            .. _input.Select(e =>
            {
                var row = new double[n + 2];
                foreach (var (name, coef) in e.Terms) row[columns[name]] += coef;
                (row[n], row[n + 1]) = (e.Rhs.x, e.Rhs.y);
                return row;
            })
        ];

        var pivots = new Dictionary<int, double[]>();
        for (var c = 0; c < n; c++)
        {
            var pivot = pending.MaxBy(r => Math.Abs(r[c]));
            if (pivot is null || Math.Abs(pivot[c]) < tolerance) continue;

            pending.Remove(pivot);
            var scale = pivot[c];
            for (var k = 0; k < pivot.Length; k++) pivot[k] /= scale;

            foreach (var row in pending.Concat(pivots.Values))
            {
                var f = row[c];
                for (var k = 0; k < row.Length; k++) row[k] -= f * pivot[k];
            }

            pivots[c] = pivot;
        }

        var t = columns[target];
        if (!pivots.TryGetValue(t, out var solved) || Enumerable.Range(0, n).Any(k => k != t && Math.Abs(solved[k]) > tolerance))
            throw new InvalidOperationException($"{target} is underdetermined");

        return new int2((int)Math.Round(solved[n]), (int)Math.Round(solved[n + 1]));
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