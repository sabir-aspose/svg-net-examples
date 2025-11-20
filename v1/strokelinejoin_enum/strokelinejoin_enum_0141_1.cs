using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // for the extension method
using Aspose.Svg.Drawing;          // contains the StrokeLineJoin enum

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var doc = new SvgDocument();

        // Build a simple polyline (a “V” shape) using the builder API
        var polyline = doc.RootElement
            .CreateElement("polyline")
            .SetAttribute("points", "20,20 80,80 140,20")   // three points
            .SetAttribute("stroke", "steelblue")
            .SetAttribute("stroke-width", "8")
            .SetAttribute("fill", "none")
            // Apply the StrokeLineJoin enum – here we choose a rounded corner
            .StrokeLineJoin(StrokeLineJoin.Round);

        // Append the element to the SVG root
        doc.RootElement.AppendChild(polyline);

        // Save the result
        doc.Save("rounded‑join.svg");
        Console.WriteLine("SVG saved as rounded‑join.svg");
    }
}
