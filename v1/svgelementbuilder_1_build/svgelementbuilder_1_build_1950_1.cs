using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (the context for the element)
        var doc = new Document();

        // 2. Create a builder for a <line> element
        var lineBuilder = new SVGLineElementBuilder()
            .Attribute("x1", "10")   // start point
            .Attribute("y1", "20")
            .Attribute("x2", "200")  // end point
            .Attribute("y2", "150")
            .Attribute("stroke", "blue")
            .Attribute("stroke-width", "2");

        // 3. Build the line and add it to the document
        var lineElement = lineBuilder.Build(doc);   // ← SVGElementBuilder<T>.Build(Document)

        // 4. (Optional) Append the line to the root <svg> element
        doc.RootElement.AppendChild(lineElement);

        // 5. Save the SVG file
        doc.Save("line.svg");
        Console.WriteLine("SVG file 'line.svg' created.");
    }
}
