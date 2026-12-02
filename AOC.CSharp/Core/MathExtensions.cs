namespace AOC.CSharp.Core;

public static class MathExtensions
{
    extension(Math)
    {
        public static int Mod(int x, int m) => (x % m + m) % m;
    }
}