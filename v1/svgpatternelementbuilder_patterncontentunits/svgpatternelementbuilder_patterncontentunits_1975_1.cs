using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SVGDocument();

        // Build a <pattern> element
        var patternBuilder = doc.RootElement
            .AddPattern()
            .Id("myPattern")                     // give the pattern an id
            .PatternUnits(CoordinateUnits.ObjectBoundingBox)   // pattern size relative to the target object
            .PatternContentUnits(CoordinateUnits.UserSpaceOnUse) // contents use user‑space coordinates
            .X(0).Y(0).Width(20).Height(20);      // pattern tile size

        // Add a simple rectangle inside the pattern
        patternBuilder
            .AddRect()
            .X(0).Y(0).Width(20).Height(20)
            .Fill("#ff0000"); // red square inside the pattern

        // Use the pattern to fill a larger rectangle in the main SVG
        doc.RootElement
            .AddRect()
            .X(0).Y(0).Width(200).Height(200)
            .Fill("url(#myPattern)");

        // Save the SVG
        doc.Save("PatternContentUnitsExample.svg");
    }
}
