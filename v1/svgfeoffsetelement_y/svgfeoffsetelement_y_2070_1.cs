using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // Load or create a simple SVG document
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // Create a <filter> element
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "myOffset");
        root.AppendChild(filter);

        // Create a <feOffset> element inside the filter
        var feOffset = (SVGFEOffsetElement)doc.CreateElement("feOffset");
        feOffset.SetAttribute("dx", "10");   // horizontal offset
        feOffset.SetAttribute("dy", "20");   // vertical offset (will be reflected in Y)
        filter.AppendChild(feOffset);

        // Access the Y property (vertical offset) – it is an SVGAnimatedLength
        SVGAnimatedLength yAnim = feOffset.Y;

        // The base (static) value of the length
        SVGLength yBase = yAnim.BaseVal;
        Console.WriteLine($"Y base value: {yBase.Value} {yBase.UnitType}");

        // If the length is animated, the animated value is available as:
        // SVGLength yAnimVal = yAnim.AnimVal;
        // (not animated in this simple example)

        // Save the SVG (optional)
        doc.Save("offset_example.svg");
    }
}
