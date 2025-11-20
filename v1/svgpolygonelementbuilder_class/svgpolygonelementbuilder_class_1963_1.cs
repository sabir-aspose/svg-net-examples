using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build a <polygon> element.
        var polygonBuilder = new SVGPolygonElementBuilder()
            // set the list of points (x1,y1 x2,y2 …)
            .Attribute("points", "50,15 90,80 10,80")
            // visual style
            .Attribute("fill", "lime")
            .Attribute("stroke", "purple")
            .Attribute("stroke-width", "2");

        // 3. Add the polygon to the document's root <svg> element.
        var polygon = polygonBuilder.Build(doc);
        doc.RootElement.AppendChild(polygon);

        // 4. Save the SVG file (optional – just to see the result).
        doc.Save("polygon.svg");
        Console.WriteLine("SVG with polygon saved.");
    }
}
