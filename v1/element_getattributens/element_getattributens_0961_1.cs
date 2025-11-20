using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file
        var doc = new SVGDocument("sample.svg");

        // Get the first <rect> element in the document
        var rect = (SVGRectElement)doc.GetElementsByTagName("rect")[0];

        // SVG namespace URI
        const string svgNs = "http://www.w3.org/2000/svg";

        // Retrieve the value of the "fill" attribute that lives in the SVG namespace
        string fillValue = rect.GetAttributeNS(svgNs, "fill");

        Console.WriteLine($"<rect> fill attribute = \"{fillValue}\"");
    }
}
