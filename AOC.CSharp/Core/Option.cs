global using static AOC.CSharp.Core.OptionFactory;

namespace AOC.CSharp.Core;

public record struct Some<T>(T Value);

public record struct None;

public union Option<T>(Some<T>, None);

public static class OptionFactory
{
    public static Option<T> some<T>(T value) => new Some<T>(value);
    public static None none => default;
}