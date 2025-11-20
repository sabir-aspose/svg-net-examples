using System;
using Aspose.Svg;          // core Aspose.SVG namespace
using Aspose.Svg.Dom;      // contains Document, Element, etc.

class Program
{
    static void Main()
    {
        // Load an existing SVG file (constructor overload that accepts a file path)
        var svgPath = "sample.svg";
        Document doc = new Document(svgPath);

        // Get the number of direct child elements of the document
        int childElementCount = doc.ChildElementCount;

        Console.WriteLine($"The SVG document contains {childElementCount} child element(s).");
    }
}
