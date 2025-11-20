using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (root <svg> element)
        var svgDoc = new SVGDocument();

        // 2. Build a <circle> element:
        //    centre at (150, 100) pixels, radius 80 pixels
        var circleBuilder = new SVGCircleElementBuilder()
                                .Cx(150)          // cx = 150px
                                .Cy(100)          // cy = 100px
                                .R(80);           // r  = 80px

        // 3. Append the built circle to the document root
        svgDoc.RootElement.AppendChild(circleBuilder.Build());

        // 4. Save the SVG file
        svgDoc.Save("circle.svg");
        Console.WriteLine("SVG with a circle saved as circle.svg");
    }
}
