using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Saving;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SVGDocument();

        // Build a <circle> element:
        //   cx = 80px, cy = 80px, radius = 50px, fill = red
        var circleBuilder = new SVGCircleElementBuilder()
                                .Cx(80)                     // x‑center (pixels by default)
                                .Cy(80)                     // y‑center
                                .R(50)                      // radius
                                .Fill("red");               // inherited from IShapeContentElementBuilder

        // Append the built circle to the root <svg> element
        doc.RootElement.AppendChild(circleBuilder.Build());

        // Save the SVG to a file (or stream)
        doc.Save("circle.svg", new SvgSaveOptions(SvgContentType.Svg));
        Console.WriteLine("SVG file 'circle.svg' created.");
    }
}
