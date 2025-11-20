using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.LoadOptions;

class Program
{
    static void Main()
    {
        // Load a simple SVG file
        var doc = new SVGDocument("sample.svg");

        // Find the first <rect> element in the document
        Element rect = doc.GetElementsByTagName("rect")[0] as Element;

        // Retrieve the value of the "fill" attribute
        string fillValue = rect.GetAttribute("fill");

        // Output the result (empty string if the attribute does not exist)
        Console.WriteLine($"<rect> fill attribute = \"{fillValue}\"");
    }
}
