using System.Diagnostics;
using Pillsgood.AdventOfCode;

namespace AOC.CSharp.Y2026;

public class Day04 : AocFixture
{
    private readonly string[] _input = Input.Get<string[]>();

    [Fact]
    public void Part1()
    {
        Answer.Submit(_input.Sum(Solve));
    }

    [Fact]
    public void Part2()
    {
        Answer.Submit(Solve(string.Concat(_input)));
    }

    private static int Solve(string str)
    {
        Span<char> slots = stackalloc char[str.Length];
        core: for (var size = 1; size <= str.Length; size++)
        {
            slots.Clear();
            for (var i = 0; i < str.Length; i++)
            {
                if (str[i] == '?') continue;

                ref var slot = ref slots[i % size];
                if (slot != 0 && slot != str[i])
                    continue core;

                slot = str[i];
            }

            return size;
        }

        throw new UnreachableException($"Unhandled: {str}");
    }
}