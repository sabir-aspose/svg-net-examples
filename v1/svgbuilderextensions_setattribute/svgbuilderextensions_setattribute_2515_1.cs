using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SVGDocument();

        // Build a <rect> element and set a few attributes.
        // The generic SetAttribute method is used for the custom "data‑info" attribute.
        doc.Root
            .AddRect()
                .X("10")                     // built‑in attribute
                .Y("20")
                .Width("150")
                .Height("80")
                .Fill("orange")
                .SetAttribute("data-info", "sample rectangle") // generic attribute
                .Class("highlight")          // another built‑in helper
                .Transform("rotate(10 85 60)"); // built‑in helper

        // Save the SVG to a file
        doc.Save("output.svg");
    }
}
