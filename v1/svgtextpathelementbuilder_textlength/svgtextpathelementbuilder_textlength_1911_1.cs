using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a simple path that will be used by <textPath>
        var path = doc.RootElement
            .AddPath()
            .SetAttribute("id", "myPath")
            .SetAttribute("d", "M 10 80 Q 95 10 180 80")
            .SetAttribute("stroke", "lightgray")
            .SetAttribute("fill", "none");

        // 3. Build a <textPath> element and force the text to be 200 px long
        var textPath = new SVGTextPathElementBuilder()
            .Href("#myPath")                     // reference the path defined above
            .TextLength(200, LengthType.Px)      // <-- the API we are demonstrating
            .Content("Aspose.SVG Text on Path"); // the actual text

        // 4. Append the built element to the SVG root
        doc.RootElement.AppendChild(textPath.Build());

        // 5. Save the result
        doc.Save("TextPathWithFixedLength.svg");
        Console.WriteLine("SVG file created.");
    }
}
