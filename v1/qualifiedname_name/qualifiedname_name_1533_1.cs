using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG document (or create one)
        var svgDoc = new SVGDocument();
        // Create a <rect> element and add it to the document
        SVGRectElement rect = (SVGRectElement)svgDoc.CreateElement("rect");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "steelblue");
        svgDoc.RootElement.AppendChild(rect);

        // Every SVGElement has a QualifiedName property
        QualifiedName qName = rect.QualifiedName;

        // Full qualified name (e.g., "rect")
        Console.WriteLine($"QualifiedName.Name = {qName.Name}");

        // For comparison, you can also read the other parts
        Console.WriteLine($"LocalName = {qName.LocalName}");
        Console.WriteLine($"Prefix    = {qName.Prefix}");
        Console.WriteLine($"Namespace = {qName.NamespaceURI}");
    }
}
