using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an existing SVG document (or create a new one)
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // Create a filter element
        var filter = (SVGFilterElement)doc.CreateElementNS(SVGNamespace.SVG, "filter");
        filter.SetAttribute("id", "myFilter");
        root.AppendChild(filter);

        // Create the <feImage> primitive inside the filter
        var feImage = (SVGFEImageElement)doc.CreateElementNS(SVGNamespace.SVG, "feImage");
        feImage.SetAttribute("href", "https://example.com/pattern.png");
        filter.AppendChild(feImage);

        // ----- Working with the Y coordinate -----
        // The Y property is an SVGAnimatedLength; we can set its base value.
        // (The property name and type are standard; adjust if the actual API differs.)
        feImage.Y.BaseVal.Value = 20;          // 20 user‑space units down
        feImage.Y.BaseVal.UnitType = SVGUnitTypes.SVG_UNIT_TYPE_USERSPACEONUSE;

        // Optionally, animate the Y coordinate (example using SVGAnimatedLength)
        var animate = (SVGAnimateElement)doc.CreateElementNS(SVGNamespace.SVG, "animate");
        animate.SetAttribute("attributeName", "y");
        animate.SetAttribute("from", "20");
        animate.SetAttribute("to", "80");
        animate.SetAttribute("dur", "5s");
        animate.SetAttribute("repeatCount", "indefinite");
        feImage.AppendChild(animate);

        // Save the SVG to a file
        doc.Save("output.svg");
        Console.WriteLine("SVG with <feImage> and Y offset saved.");
    }
}
