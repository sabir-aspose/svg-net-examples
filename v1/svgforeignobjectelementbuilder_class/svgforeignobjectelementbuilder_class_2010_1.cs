using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build a <foreignObject> that contains a simple HTML paragraph.
        var foreignBuilder = new SVGForeignObjectElementBuilder()
            .SetX(10)                     // left offset
            .SetY(20)                     // top offset
            .SetWidth(200)                // width of the foreign object
            .SetHeight(100)               // height of the foreign object
            .SetTextContent("<p style='font-family:Arial;color:red;'>Hello, HTML inside SVG!</p>")
            .Attribute("requiredExtensions", "http://www.w3.org/1999/xhtml"); // optional extra attribute

        // 3. Build the element and add it to the root <svg>.
        SVGForeignObjectElement foreignObj = foreignBuilder.Build(doc);
        doc.RootElement.AppendChild(foreignObj);

        // 4. Save the SVG file.
        doc.Save("foreignObject_example.svg");
        Console.WriteLine("SVG with <foreignObject> saved.");
    }
}
