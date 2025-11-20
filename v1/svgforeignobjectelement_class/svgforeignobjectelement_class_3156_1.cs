using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (200 × 200 px)
        var doc = new SVGDocument();
        doc.Root.SetAttribute("width", "200");
        doc.Root.SetAttribute("height", "200");

        // 2. Build a <foreignObject> that will contain a small HTML fragment
        var foreignBuilder = new SVGForeignObjectElementBuilder();

        // IRectAttributeSetter – set the rectangle of the foreignObject
        foreignBuilder.SetX(20);      // x = 20
        foreignBuilder.SetY(30);      // y = 30
        foreignBuilder.SetWidth(160); // width = 160
        foreignBuilder.SetHeight(100); // height = 100

        // ITextContentSetter – embed HTML markup
        foreignBuilder.SetTextContent("<div style='font-family:Arial;color:#0066CC;'>Hello from HTML</div>");

        // 3. Build the element and attach it to the SVG root
        SVGForeignObjectElement foreignObject = foreignBuilder.Build();
        doc.Root.AppendChild(foreignObject);

        // 4. (Optional) read back the animated X coordinate
        Console.WriteLine($"foreignObject X = {foreignObject.X.BaseVal.Value}");

        // Save the result – you can open the file in any browser or SVG viewer
        doc.Save("foreignObject_example.svg");
    }
}
