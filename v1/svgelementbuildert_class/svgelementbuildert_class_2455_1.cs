using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (width/height are optional here)
        var doc = new Document();

        // 2. Initialise the concrete builder for a <line> element
        var lineBuilder = new SVGLineElementBuilder()
            .Attribute("x1", "20")   // start‑point X
            .Attribute("y1", "20")   // start‑point Y
            .Attribute("x2", "180")  // end‑point X
            .Attribute("y2", "180")  // end‑point Y
            .Attribute("stroke", "blue")
            .Attribute("stroke-width", "4");

        // 3. Build the element and attach it to the document
        var lineElement = lineBuilder.Build(doc);
        doc.RootElement.AppendChild(lineElement);

        // 4. Save the SVG file
        doc.Save("simple-line.svg");
        Console.WriteLine("SVG created: simple-line.svg");
    }
}
