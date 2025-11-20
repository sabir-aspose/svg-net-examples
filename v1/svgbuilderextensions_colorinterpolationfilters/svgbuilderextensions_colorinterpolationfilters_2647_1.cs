using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Builder.Enums;   // contains ColorInterpolation

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SVGDocument();

        // Build a simple rectangle and set the colour‑interpolation‑filters attribute
        doc.Root()
           .AddRect(10, 10, 200, 100)               // x, y, width, height
           .Fill("orange")                          // fill colour (builder method from the API)
           .ColorInterpolationFilters(ColorInterpolation.LinearRGB); // ← our call

        // Save the SVG file
        doc.Save("rectangle-with-filter-color-interpolation.svg");
    }
}
