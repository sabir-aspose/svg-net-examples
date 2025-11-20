using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SVGDocument();

        // Build the root <svg> element with a viewBox
        var svgBuilder = doc.RootElement
            .SetAttribute("width", "200")
            .SetAttribute("height", "200")
            .SetAttribute("viewBox", "0 0 100 100")
            // <-- set preserveAspectRatio to centre the content and meet the viewBox
            .SetPreserveAspectRatio(AspectRatioAlign.XMidYMid, AspectRatioScaling.Meet);

        // Add a simple rectangle so we can see the effect
        var rect = new SVGRectElement(doc)
        {
            X = new SVGLength(10),
            Y = new SVGLength(10),
            Width = new SVGLength(80),
            Height = new SVGLength(80),
            Fill = new SVGPaint("orange")
        };
        doc.RootElement.AppendChild(rect);

        // Save the SVG
        doc.Save("output.svg");
        Console.WriteLine("SVG created with preserveAspectRatio attribute.");
    }
}
