using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder extensions
using Aspose.Svg.Dom;              // SVGDocument, etc.

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var svg = new SVGDocument();

        // 2. Add a rectangle that will be clipped
        var rect = svg.RootElement
                      .AddRectangle(0, 0, 200, 150)          // x, y, width, height
                      .Fill("steelblue")                     // fill colour
                      // 3. Apply a circular clip‑path (radius 60, centred at 100,75)
                      .ClipPath(cb => cb.Circle(
                                    cx: 100,               // centre‑x
                                    cy: 75,                // centre‑y
                                    r: 60,                 // radius
                                    lengthType: LengthType.UserSpaceOnUse));

        // 4. Save the SVG file
        svg.Save("ClippedRectangle.svg");
    }
}
