using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own path)
        var doc = new SVGDocument("sample.svg");

        // Find the first <rect> element in the document
        var rects = doc.RootElement.GetElementsByTagName("rect");
        if (rects.Length == 0) return;

        var rect = (SVGElement)rects[0];

        // Namespace URI for the standard SVG attributes
        const string svgNs = "http://www.w3.org/2000/svg";

        // Check whether the <rect> has an attribute "fill" in the SVG namespace
        bool hasFill = rect.HasAttributeNS(svgNs, "fill");
        Console.WriteLine($"<rect> has 'fill' attribute: {hasFill}");

        // Check a namespaced custom attribute, e.g. xmlns:my="http://example.com/my"
        const string customNs = "http://example.com/my";
        bool hasCustom = rect.HasAttributeNS(customNs, "data");
        Console.WriteLine($"<rect> has custom 'my:data' attribute: {hasCustom}");
    }
}
