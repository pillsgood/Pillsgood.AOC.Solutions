using AOC.CSharp;
using Pillsgood.AdventOfCode;
using Pillsgood.AdventOfCode.Login;

[assembly: AssemblyFixture(typeof(Setup))]
[assembly: CaptureConsole(CaptureOut = true, CaptureError = true)]

namespace AOC.CSharp;

public sealed class Setup : IDisposable
{
    private readonly IDisposable _lifetime;

    public Setup()
    {
        var dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "pillsgood.adventofcode");

        Directory.CreateDirectory(dir);

        _lifetime = Aoc.Start(config =>
        {
            config.WithLogin();
            config.WithCachePath(Path.Combine(dir, "store.db"));
        });
    }

    public void Dispose() => _lifetime.Dispose();
}