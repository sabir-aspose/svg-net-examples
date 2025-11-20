using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class CombineDemo
{
    static void Main()
    {
        // 1. Load an SVG that contains two basic shapes (a rectangle and a circle)
        //    Both shapes must have an id so we can retrieve them.
        var doc = new SVGDocument("shapes.svg");

        // 2. Get the two geometry elements from the document.
        //    They are returned as SVGGeometryElement because both <rect> and <circle>
        //    derive from that class.
        var rect = (SVGGeometryElement)doc.GetElementById("myRect");
        var circle = (SVGGeometryElement)doc.GetElementById("myCircle");

        // 3. Combine the rectangle with the circle using a Boolean Union.
        //    The BooleanPathOp enum provides the four supported operations.
        SVGPathElement resultPath = rect.Combine(circle, BooleanPathOp.Union);

        // 4. (Optional) Insert the resulting path into the SVG so it becomes visible.
        //    The returned element is not part of the DOM yet.
        doc.RootElement.AppendChild(resultPath);

        // 5. Save the modified SVG.
        doc.Save("combined.svg");
        Console.WriteLine("Combined SVG saved as combined.svg");
    }
}
