using System.Text.RegularExpressions;
using Pillsgood.AdventOfCode;

namespace AOC.CSharp.Y2026;

public partial class Day07 : AocFixture
{
    private readonly Equation[] _input =
    [
        .. Input.Get<string[]>()
            .Select(str => str switch
            {
                _ when Patterns.Constant.Match(str) is { Success: true, Groups: [_, { Value: var t }, { Value: var p }] }
                    => Equation.Create(double2.Parse(p), [(t, 1)]),
                _ when Patterns.Offset.Match(str) is { Success: true, Groups: [_, { Value: var t }, { Value: var d }, { Value: var s }] }
                    => Equation.Create(double2.Parse(d), [(t, 1), (s, -1)]),
                _ when Patterns.Between.Match(str) is { Success: true, Groups: [_, { Value: var t }, { Value: var a }, { Value: var b }] }
                    => Equation.Create(default, [(t, 2), (a, -1), (b, -1)]),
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
        List<Equation> pending = [.. _input];
        var solved = new Dictionary<string, Equation>();

        foreach (var variable in _input.SelectMany(e => e.Terms.Keys).Distinct())
        {
            var candidate = pending.Where(e => e[variable] != 0).MaxBy(e => Math.Abs(e[variable]));
            if (candidate is null) continue;

            pending.Remove(candidate);
            var pivot = candidate / candidate[variable];

            pending = [.. pending.Select(Eliminate)];
            foreach (var (v, e) in solved.ToList()) solved[v] = Eliminate(e);
            solved[variable] = pivot;

            Equation Eliminate(Equation e) => e[variable] == 0 ? e : e - pivot * e[variable];
        }

        return solved.GetValueOrDefault(target) is { Terms.Count: 1, Rhs: var p }
            ? new int2((int)Math.Round(p.x), (int)Math.Round(p.y))
            : throw new InvalidOperationException($"{target} is underdetermined");
    }

    private sealed record Equation(IReadOnlyDictionary<string, double> Terms, double2 Rhs)
    {
        private const double Tolerance = 1e-9;

        public double this[string variable] => Terms.GetValueOrDefault(variable);

        public static Equation Create(double2 rhs, (string Variable, double Coefficient)[] terms)
        {
            var dict = new Dictionary<string, double>();
            foreach (var (variable, coefficient) in terms) dict[variable] = dict.GetValueOrDefault(variable) + coefficient;
            return new Equation(dict, rhs);
        }

        public static Equation operator *(Equation e, double s) => new(e.Terms.ToDictionary(t => t.Key, t => t.Value * s), e.Rhs * s);

        public static Equation operator /(Equation e, double s) => e * (1 / s);

        public static Equation operator -(Equation a, Equation b)
        {
            var terms = new Dictionary<string, double>(a.Terms);
            foreach (var (variable, coefficient) in b.Terms) terms[variable] = terms.GetValueOrDefault(variable) - coefficient;
            foreach (var (variable, coefficient) in terms)
                if (Math.Abs(coefficient) < Tolerance)
                    terms.Remove(variable);
            return new Equation(terms, a.Rhs - b.Rhs);
        }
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