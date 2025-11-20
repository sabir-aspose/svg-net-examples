using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Build a radial gradient:
        //    – centre at (50, 30)  (cx = 50, cy = 30)
        //    – radius = 40
        //    – two colour stops (red → blue)
        var gradientBuilder = doc.Root.AddRadialGradient(
            cx: (50, LengthType.Px),          // optional, shown for completeness
            cy: (30, LengthType.Px),          // <-- sets the 'cy' attribute
            r:  (40, LengthType.Px));

        gradientBuilder
            .AddStop(0.0, "red")   // 0% offset – red
            .AddStop(1.0, "blue"); // 100% offset – blue

        // 3. Use the gradient as a fill for a rectangle
        doc.Root.AddRect(10, 10, 180, 180)
                .SetAttribute("fill", $"url(#{gradientBuilder.Id})");

        // 4. Save the SVG
        doc.Save("RadialGradientWithCy.svg");
    }
}
