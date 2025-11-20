using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document builder
        var docBuilder = new SVGDocumentBuilder();

        // Build an <svg> root element
        docBuilder.AddSvg(svg =>
        {
            // Add a <text> element
            svg.AddText(text =>
            {
                // Add a <tspan> with a horizontal offset using Dx (if available)
                // The Dx method would look similar to other attribute setters:
                // text.AddTSpan(tspan => tspan.Dx(20).Content("Hello, Aspose!"));
                // Since Dx is not documented in the provided context, we illustrate the pattern:
                // (Replace the line below with the actual Dx call when you have the API reference.)
                // tspan.Dx(20);
            });
        });

        // Save the SVG to a file
        docBuilder.Save("output.svg");
    }
}
