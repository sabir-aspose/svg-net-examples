using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Builder.Path;   // contains PathBuilder

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (root <svg> element)
        var doc = new SVGDocument();

        // 2. Build a <path> element that draws a simple triangle
        var pathBuilder = new SVGPathElementBuilder()
            .D(pb =>               // configure the 'd' attribute
            {
                // PathBuilder API (standard SVG commands)
                pb.MoveTo(50, 10);   // M 50 10
                pb.LineTo(90, 90);   // L 90 90
                pb.LineTo(10, 90);   // L 10 90
                pb.ClosePath();      // Z
            })
            .Stroke("black")          // optional: set stroke colour
            .Fill("none");            // optional: set fill

        // 3. Add the built <path> to the document
        doc.RootElement.AppendChild(pathBuilder.Build());

        // 4. Save the SVG file
        doc.Save("triangle.svg");
    }
}
