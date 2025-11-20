using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (width 200 px, height 200 px)
        var doc = new SVGDocument();
        var root = doc.RootElement;               // <svg> element

        // 2. Build a polygon: a triangle with a red fill and a black stroke
        var polygonBuilder = new SVGPolygonElementBuilder()
                                 .Attribute("points", "50,10 150,10 100,150") // three vertices
                                 .Attribute("fill",   "red")
                                 .Attribute("stroke", "black")
                                 .Attribute("stroke-width", "2");

        // 3. Get the concrete SVGPolygonElement from the builder
        SVGPolygonElement polygon = polygonBuilder.Build();

        // 4. Append the polygon to the SVG document
        root.AppendChild(polygon);

        // 5. Save the SVG file
        doc.Save("triangle.svg");
        Console.WriteLine("SVG file 'triangle.svg' created.");
    }
}
