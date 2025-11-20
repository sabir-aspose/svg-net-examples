using System;
using Aspose.Svg;               // Core SVG types
using Aspose.Svg.Builder;      // ClipPathBuilder and related enums

class Program
{
    static void Main()
    {
        // 1️⃣  Build a circular clip‑path:  radius = 50 px, centre (100,100)
        string circleClip = new ClipPathBuilder()
                                .Circle(radius: 50, centerX: 100, centerY: 100, type: LengthType.Px)
                                .Build();

        // 2️⃣  Build a polygonal clip‑path (triangle)
        string polygonClip = new ClipPathBuilder()
                                 .Polygon(0, 0,   200, 0,   100, 150)   // three vertices
                                 .Build();

        // 3️⃣  Build a clip‑path that references an external <clipPath> element
        string externalClip = new ClipPathBuilder()
                                  .ClipSourceId("myClipPathId")
                                  .Build();

        // 4️⃣  Disable clipping
        string noneClip = new ClipPathBuilder()
                              .None()
                              .Build();

        // Output the generated values
        Console.WriteLine("Circle clip‑path : " + circleClip);
        Console.WriteLine("Polygon clip‑path: " + polygonClip);
        Console.WriteLine("External clip‑path: " + externalClip);
        Console.WriteLine("No clipping      : " + noneClip);
    }
}
