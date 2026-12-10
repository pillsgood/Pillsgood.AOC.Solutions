using System.Numerics;
using AOC.CSharp.Core;
using Pillsgood.AdventOfCode;

namespace AOC.CSharp.Y2026;

public class Day09 : AocFixture
{
    private readonly string[] _input = Input.Get<string[]>();

    [Fact]
    public void Part1()
    {
        const uint right = 0b0001, down = 0b0010, left = 0b0100, up = 0b1000;

        int width = _input[0].Length + 2, height = _input.Length + 2;

        var times = new long[16];
        times[up | down] = 2;
        times[left | right] = 3;
        times[right | down] = 5;
        times[left | down] = 7;
        times[right | up] = 11;
        times[left | up] = 13;

        (int offset, uint direction, uint reverse)[] directions =
        [
            (1, right, left),
            (width, down, up),
            (-1, left, right),
            (-width, up, down)
        ];

        var map = new uint[width * height];
        var queue = new Queue<int>();
        var printTime = 0L;
        for (var j = 1; j < height - 1; j++)
        for (var i = 1; i < width - 1; i++)
        {
            var index = j * width + i;
            var cell = map[index] = _input[j - 1][i - 1] switch
            {
                '#' => 0,
                '.' => 0b1111,
                '|' => up | down,
                '-' => left | right,
                'F' => down | right,
                'L' => up | right,
                'J' => up | left,
                '7' => down | left,
                _ => throw new ArgumentOutOfRangeException()
            };
            if (cell == 0b1111) queue.Enqueue(index);
            printTime += times[cell] * (j + (i - 1) * 1000L);
        }

        while (queue.TryDequeue(out var index))
        {
            var cell = map[index];
            if (BitOperations.PopCount(cell) <= 2) continue;

            uint confirmed = 0, potential = 0;
            foreach (var (offset, direction, reverse) in directions)
            {
                var neighbor = map[index + offset];
                if ((cell & direction) == 0 || (neighbor & reverse) == 0) continue;
                if (BitOperations.PopCount(neighbor) == 2) confirmed |= direction;
                else potential |= direction;
            }

            var next = BitOperations.PopCount(confirmed) == 2 ? confirmed : confirmed | potential;
            if (next == cell) continue;

            map[index] = next;
            printTime += (times[next] - times[cell]) * (index / width + (index % width - 1) * 1000L);
            foreach (var (offset, _, _) in directions)
                if (BitOperations.PopCount(map[index + offset]) > 2) queue.Enqueue(index + offset);
        }

        Answer.Submit(printTime);
    }
}