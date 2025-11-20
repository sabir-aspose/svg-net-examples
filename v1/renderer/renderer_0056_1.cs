using System;
using System.Threading;
using Aspose.Svg.Rendering;   // Namespace that contains Renderer, IDevice, etc.

/// <summary>
/// Very simple renderer that treats the source as a string
/// and writes it to the console. It demonstrates the required
/// members of Renderer<TSource>.
/// </summary>
class MyStringRenderer : Renderer<string>
{
    // Render a single source.
    public override void Render(IDevice device, string source)
        => Console.WriteLine(source);

    // Render multiple sources – other overloads are required by the abstract base.
    public override void Render(IDevice device, params string[] sources)
        => Console.WriteLine(string.Join(", ", sources));

    public override void Render(IDevice device, CancellationToken token, params string[] sources)
        => Console.WriteLine(string.Join(", ", sources));

    public override void Render(IDevice device, TimeSpan timeout, params string[] sources)
        => Console.WriteLine(string.Join(", ", sources));

    public override void Render(IDevice device, int quality, params string[] sources)
        => Console.WriteLine(string.Join(", ", sources));
}

class Program
{
    static void Main()
    {
        // The renderer is disposable – use a using‑statement.
        using var renderer = new MyStringRenderer();

        // Device is the output target; for this demo we pass null because
        // the implementation only writes to the console.
        renderer.Render(null, "Hello from Aspose.Svg Renderer!");
    }
}
