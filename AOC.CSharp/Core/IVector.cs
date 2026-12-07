using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AOC.CSharp.Core;

public interface IVector<TSelf, T> :
    IEquatable<TSelf>,
    IEqualityOperators<TSelf, TSelf, bool>,
    IAdditionOperators<TSelf, TSelf, TSelf>,
    ISubtractionOperators<TSelf, TSelf, TSelf>,
    IUnaryPlusOperators<TSelf, TSelf>,
    IUnaryNegationOperators<TSelf, TSelf>,
    IAdditiveIdentity<TSelf, TSelf>,
    IMultiplicativeIdentity<TSelf, TSelf>,
    IMultiplyOperators<TSelf, TSelf, TSelf>,
    IDivisionOperators<TSelf, T, TSelf>,
    IParsable<TSelf>
    where T : unmanaged, INumber<T>
    where TSelf : unmanaged, IVector<TSelf, T>
{
    static abstract TSelf operator *(TSelf left, T right);
    static abstract TSelf operator *(T left, TSelf right);
    static virtual int Size => Unsafe.SizeOf<TSelf>() / Unsafe.SizeOf<T>();

    static virtual ReadOnlySpan<T> AsSpan(in TSelf vector) =>
        MemoryMarshal.Cast<TSelf, T>(new ReadOnlySpan<TSelf>(in vector));

    static virtual TSelf Create(ReadOnlySpan<T> components)
    {
        if (components.Length != TSelf.Size)
        {
            throw new ArgumentException($"Expected {TSelf.Size} components, got {components.Length}.", nameof(components));
        }

        return MemoryMarshal.Read<TSelf>(MemoryMarshal.AsBytes(components));
    }
}

public static class VectorOperations
{
    public static bool EqualityOperator<TVector, TNumber>(in TVector left, in TVector right)
        where TVector : unmanaged, IVector<TVector, TNumber>
        where TNumber : unmanaged, INumber<TNumber>
    {
        var l = TVector.AsSpan(in left);
        var r = TVector.AsSpan(in right);
        for (var i = 0; i < l.Length; i++)
        {
            if (l[i] != r[i])
            {
                return false;
            }
        }

        return true;
    }

    public static bool Equals<TVector, TNumber>(in TVector left, in TVector right)
        where TVector : unmanaged, IVector<TVector, TNumber>
        where TNumber : unmanaged, INumber<TNumber> =>
        TVector.AsSpan(in left).SequenceEqual(TVector.AsSpan(in right));

    public static int GetHashCode<TVector, TNumber>(in TVector vector)
        where TVector : unmanaged, IVector<TVector, TNumber>
        where TNumber : unmanaged, INumber<TNumber>
    {
        var hash = new HashCode();
        foreach (var component in TVector.AsSpan(in vector))
        {
            hash.Add(component);
        }

        return hash.ToHashCode();
    }

    public static TVector Add<TVector, TNumber>(in TVector left, in TVector right)
        where TVector : unmanaged, IVector<TVector, TNumber>
        where TNumber : unmanaged, INumber<TNumber>
    {
        var l = TVector.AsSpan(in left);
        var r = TVector.AsSpan(in right);
        Span<TNumber> components = stackalloc TNumber[TVector.Size];
        for (var i = 0; i < components.Length; i++)
        {
            components[i] = l[i] + r[i];
        }

        return TVector.Create(components);
    }

    public static TVector Subtract<TVector, TNumber>(in TVector left, in TVector right)
        where TVector : unmanaged, IVector<TVector, TNumber>
        where TNumber : unmanaged, INumber<TNumber>
    {
        var l = TVector.AsSpan(in left);
        var r = TVector.AsSpan(in right);
        Span<TNumber> components = stackalloc TNumber[TVector.Size];
        for (var i = 0; i < components.Length; i++)
        {
            components[i] = l[i] - r[i];
        }

        return TVector.Create(components);
    }

    public static TVector Negate<TVector, TNumber>(in TVector vector)
        where TVector : unmanaged, IVector<TVector, TNumber>
        where TNumber : unmanaged, INumber<TNumber>
    {
        var v = TVector.AsSpan(in vector);
        Span<TNumber> components = stackalloc TNumber[TVector.Size];
        for (var i = 0; i < components.Length; i++)
        {
            components[i] = -v[i];
        }

        return TVector.Create(components);
    }

    public static TVector Multiply<TVector, TNumber>(in TVector left, in TVector right)
        where TVector : unmanaged, IVector<TVector, TNumber>
        where TNumber : unmanaged, INumber<TNumber>
    {
        var l = TVector.AsSpan(in left);
        var r = TVector.AsSpan(in right);
        Span<TNumber> components = stackalloc TNumber[TVector.Size];
        for (var i = 0; i < components.Length; i++)
        {
            components[i] = l[i] * r[i];
        }

        return TVector.Create(components);
    }

    public static TVector Multiply<TVector, TNumber>(in TVector left, in TNumber right)
        where TVector : unmanaged, IVector<TVector, TNumber>
        where TNumber : unmanaged, INumber<TNumber>
    {
        var l = TVector.AsSpan(in left);
        Span<TNumber> components = stackalloc TNumber[TVector.Size];
        for (var i = 0; i < components.Length; i++)
        {
            components[i] = l[i] * right;
        }

        return TVector.Create(components);
    }

    public static TVector Divide<TVector, TNumber>(in TVector left, in TNumber right)
        where TVector : unmanaged, IVector<TVector, TNumber>
        where TNumber : unmanaged, INumber<TNumber>
    {
        var l = TVector.AsSpan(in left);
        Span<TNumber> components = stackalloc TNumber[TVector.Size];
        for (var i = 0; i < components.Length; i++)
        {
            components[i] = l[i] / right;
        }

        return TVector.Create(components);
    }

    public static TVector Parse<TVector, TNumber>(string s, IFormatProvider? provider)
        where TVector : unmanaged, IVector<TVector, TNumber>
        where TNumber : unmanaged, INumber<TNumber> =>
        TryParse<TVector, TNumber>(s, provider, out var result)
            ? result
            : throw new FormatException($"Invalid vector: '{s}'");

    public static bool TryParse<TVector, TNumber>([NotNullWhen(true)] string? s, IFormatProvider? provider,
        out TVector result)
        where TVector : unmanaged, IVector<TVector, TNumber>
        where TNumber : unmanaged, INumber<TNumber>
    {
        result = default;
        if (s is null)
        {
            return false;
        }

        var span = s.AsSpan().Trim();
        if (span is ['(', .. var inner, ')'])
        {
            span = inner;
        }

        Span<TNumber> components = stackalloc TNumber[TVector.Size];
        var count = 0;
        foreach (var range in span.Split(','))
        {
            if (count == components.Length ||
                !TNumber.TryParse(span[range].Trim(), provider, out components[count++]))
            {
                return false;
            }
        }

        if (count != components.Length)
        {
            return false;
        }

        result = TVector.Create(components);
        return true;
    }
}