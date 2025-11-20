using System;
using Aspose.Svg;
using Aspose.Svg.Builder;   // contains TimingValueBuilder

class Program
{
    static void Main()
    {
        // Build a timing value that is simply "indefinite"
        string timing = new TimingValueBuilder()
                            .AddIndefinite()   // <-- adds the indefinite keyword
                            .Build();          // produces the final string

        Console.WriteLine($"Timing value: {timing}");

        // The string can now be used when creating an SVG animation,
        // e.g. <animate begin="indefinite" ... />
    }
}
