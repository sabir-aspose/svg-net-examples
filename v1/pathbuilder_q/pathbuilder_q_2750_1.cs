using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a path: move to (20,20), draw a quadratic Bézier curve,
        //    then line to (80,20) and close the shape.
        var pathData = new PathBuilder()
            .M(20, 20)                 // Move to start point
            .Q(40, 0, 60, 20)          // Quadratic Bézier (control (40,0), end (60,20))
            .L(80, 20)                 // Straight line
            .Z()                       // Close path
            .Build();                  // Get the "d" attribute string

        // 3. Create the <path> element and assign the generated data.
        var path = (SVGPathElement)doc.CreateElement("path");
        path.SetAttribute("d", pathData);
        path.SetAttribute("stroke", "black");
        path.SetAttribute("fill", "none");

        // 4. Add the path to the SVG root.
        doc.RootElement.AppendChild(path);

        // 5. Save the SVG (optional – just to see the result).
        doc.Save("quadratic_bezier.svg");
    }
}
