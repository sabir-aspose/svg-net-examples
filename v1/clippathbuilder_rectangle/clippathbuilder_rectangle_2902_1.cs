using System;
using Aspose.Svg;               // Core Aspose.SVG namespace
using Aspose.Svg.Builder;       // Contains ClipPathBuilder and LengthType

class Program
{
    static void Main()
    {
        // 1️⃣ Create a builder
        var clipBuilder = new ClipPathBuilder();

        // 2️⃣ Define a rectangle clip‑path:
        //    x = 20, y = 10, width = 100, height = 50,
        //    rx = 5 (horizontal radius), ry = 5 (vertical radius),
        //    using pixel units.
        clipBuilder.Rectangle(
            x: 20,          // left‑top X
            y: 10,          // left‑top Y
            width: 100,     // rectangle width
            height: 50,     // rectangle height
            rx: 5,          // optional rounded‑corner radius (horizontal)
            ry: 5,          // optional rounded‑corner radius (vertical)
            type: LengthType.Px);   // unit type (pixels)

        // 3️⃣ Build the CSS clip‑path string
        string cssClipPath = clipBuilder.Build();

        // 4️⃣ Output the result (you could assign this to an SVG element’s style)
        Console.WriteLine($"clip-path: {cssClipPath};");
    }
}
