using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var svgDoc = new SVGDocument("sample.svg");   // <-- replace with your file

        // Get the first <rect> element (or any element you know exists)
        Element rect = (Element)svgDoc.RootElement.GetElementsByTagName("rect")[0];

        // Access an attribute – e.g., the "fill" attribute
        Attr fillAttr = (Attr)rect.Attributes.GetNamedItem("fill");

        // Read the NodeType code of the attribute
        ushort nodeTypeCode = fillAttr.NodeType;

        // Output the result
        Console.WriteLine($"Attribute name : {fillAttr.NodeName}");
        Console.WriteLine($"NodeType code  : {nodeTypeCode}");
    }
}
