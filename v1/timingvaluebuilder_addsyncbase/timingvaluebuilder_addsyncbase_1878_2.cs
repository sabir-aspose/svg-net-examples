using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Build a timing value that starts 0.5 s after the *end* of element #rect1
        var timing = new TimingValueBuilder()
                         .AddSyncbase("rect1", "end", TimeSpan.FromSeconds(0.5))
                         .Build();          // => "rect1.end+0.5s"

        // Use the timing string – for example, assign it to the 'begin' attribute
        // of an <animate> element (here we just show the string).
        Console.WriteLine($"Animation begin timing: {timing}");
    }
}
