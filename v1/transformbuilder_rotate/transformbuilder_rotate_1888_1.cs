using System;
using Aspose.Svg;                 // core namespace
using Aspose.Svg.Builder;        // TransformBuilder lives here

class Program
{
    static void Main()
    {
        // 1. Create a new TransformBuilder
        var builder = new TransformBuilder();

        // 2. Add a rotation of 45° around point (10,20)
        //    (you can chain more transforms if needed)
        builder.Rotate(45, 10, 20);

        // 3. Optionally add another transform, e.g. a translation
        builder.Translate(30, 0);

        // 4. Build the final SVG transform attribute string
        string transformAttr = builder.Build();

        // 5. Show the result
        Console.WriteLine($"transform=\"{transformAttr}\"");
        // Output: transform="rotate(45 10 20) translate(30 0)"
    }
}
