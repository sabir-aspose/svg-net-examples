using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (the file may contain an XML encoding declaration)
        Document svgDoc = new Document("sample.svg");

        // Retrieve the declared character set
        string charset = svgDoc.CharacterSet;

        // Show the result
        Console.WriteLine($"Document character set: {charset}");
    }
}
