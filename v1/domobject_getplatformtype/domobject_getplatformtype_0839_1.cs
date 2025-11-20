using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (any simple SVG will do)
        var doc = new SVGDocument("sample.svg");

        // The document element (<svg>) is a DOMObject
        DOMObject root = doc.DocumentElement;

        // Retrieve the ECMAScript (script) type that backs this node
        Type scriptType = root.GetPlatformType();

        // Show the result
        Console.WriteLine($"Root element script type: {scriptType.FullName}");
    }
}
