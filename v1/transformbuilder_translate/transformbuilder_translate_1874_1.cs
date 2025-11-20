using System;
using Aspose.Svg.Builder;   // contains TransformBuilder

class Program
{
    static void Main()
    {
        // 1. Create a new builder.
        var builder = new TransformBuilder();

        // 2. Add a translate transform (move 30 units right, 50 units down).
        builder.Translate(30, 50);

        // 3. Build the SVG transform attribute string.
        string transformAttr = builder.Build();   // => "translate(30 50)"

        // 4. Use the string – here we just print it.
        Console.WriteLine($"transform=\"{transformAttr}\"");
    }
}
