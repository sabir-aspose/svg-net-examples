using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (width=200, height=100)
        var doc = new Document();
        var svgRoot = doc.RootElement;
        svgRoot.SetAttribute("width", "200");
        svgRoot.SetAttribute("height", "100");

        // 2. Build a <rect> element using the generic builder
        var rectBuilder = new SVGRectElementBuilder()
            .Attribute("x", "10")          // position
            .Attribute("y", "20")
            .Attribute("width", "180")
            .Attribute("height", "60")
            .Attribute("fill", "#4CAF50"); // <-- generic attribute

        // 3. Create the element and add it to the document
        var rect = (SVGRectElement)rectBuilder.BuildElement(doc);
        svgRoot.AppendChild(rect);

        // 4. Save the SVG file
        doc.Save("rectangle.svg");
        Console.WriteLine("SVG saved as rectangle.svg");
    }
}
