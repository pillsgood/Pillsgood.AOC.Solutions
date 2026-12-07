global using int2 = AOC.CSharp.Core.Vector2<int>;
global using long2 = AOC.CSharp.Core.Vector2<long>;
global using float2 = AOC.CSharp.Core.Vector2<float>;
global using double2 = AOC.CSharp.Core.Vector2<double>;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;

namespace AOC.CSharp.Core;

public readonly struct Vector2<T>(T x, T y) : IVector<Vector2<T>, T>
    where T : unmanaged, INumber<T>
{
    public readonly T x = x;
    public readonly T y = y;

    public static bool operator ==(Vector2<T> left, Vector2<T> right) =>
        VectorOperations.EqualityOperator<Vector2<T>, T>(in left, in right);

    public static bool operator !=(Vector2<T> left, Vector2<T> right) => !(left == right);

    public bool Equals(Vector2<T> other) => VectorOperations.Equals<Vector2<T>, T>(in this, in other);

    public override bool Equals(object? obj) => obj is Vector2<T> other && Equals(other);

    public override int GetHashCode() => VectorOperations.GetHashCode<Vector2<T>, T>(in this);

    public static Vector2<T> AdditiveIdentity => new(T.AdditiveIdentity, T.AdditiveIdentity);

    public static Vector2<T> operator +(Vector2<T> left, Vector2<T> right) =>
        VectorOperations.Add<Vector2<T>, T>(in left, in right);

    public static Vector2<T> operator -(Vector2<T> left, Vector2<T> right) =>
        VectorOperations.Subtract<Vector2<T>, T>(in left, in right);

    public static Vector2<T> operator +(Vector2<T> value) => value;

    public static Vector2<T> operator -(Vector2<T> value) =>
        VectorOperations.Negate<Vector2<T>, T>(in value);

    public static Vector2<T> MultiplicativeIdentity => new(T.MultiplicativeIdentity, T.MultiplicativeIdentity);

    public static Vector2<T> operator *(Vector2<T> left, Vector2<T> right) =>
        VectorOperations.Multiply<Vector2<T>, T>(in left, in right);

    public static Vector2<T> operator *(Vector2<T> left, T right) =>
        VectorOperations.Multiply(in left, right);

    public static Vector2<T> operator *(T left, Vector2<T> right) =>
        right * left;

    public static Vector2<T> operator /(Vector2<T> left, T right) =>
        VectorOperations.Divide(in left, right);

    public static Vector2<T> Parse(string s) => Parse(s, null);

    public static Vector2<T> Parse(string s, IFormatProvider? provider) =>
        VectorOperations.Parse<Vector2<T>, T>(s, provider);

    public static bool TryParse([NotNullWhen(true)] string? s, out Vector2<T> result) =>
        TryParse(s, null, out result);

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out Vector2<T> result) =>
        VectorOperations.TryParse<Vector2<T>, T>(s, provider, out result);
}