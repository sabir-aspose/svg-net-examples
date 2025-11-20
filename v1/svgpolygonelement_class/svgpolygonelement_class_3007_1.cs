using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // builder classes
using Aspose.Svg.Dom;              // SVGDocument, SVGPolygonElement

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new SVG document (empty root <svg>)
        var doc = new SVGDocument();

        // 2️⃣ Build a <polygon> element – three points: (50,0) (100,100) (0,100)
        var polygonBuilder = new SVGPolygonElementBuilder()
                                 .Attribute("points", "50,0 100,100 0,100")
                                 .Attribute("fill", "orange");

        // Build returns an SVGPolygonElement that can be inserted into the DOM
        SVGPolygonElement polygon = polygonBuilder.Build(doc);

        // Append the polygon to the root <svg> element
        doc.RootElement.AppendChild(polygon);

        // 3️⃣ Save the SVG file
        doc.Save("triangle.svg");

        // -------------------------------------------------
        // 4️⃣ Load the file again and read the points back
        var loadedDoc = new SVGDocument("triangle.svg");
        var loadedPolygon = (SVGPolygonElement)loadedDoc.RootElement
                                 .GetElementsByTagName("polygon")[0];

        Console.WriteLine("Polygon points:");
        foreach (var pt in loadedPolygon.Points)          // Points = SVGPointList
        {
            Console.WriteLine($"  ({pt.X}, {pt.Y})");
        }
    }
}
