using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // SVG DOM classes
using Aspose.Svg.Dom.Svg;      // SVGPatternElement, SVGAnimatedLength

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <pattern> element
        var doc = new SVGDocument("pattern-example.svg");

        // Find the first <pattern> element in the document
        var pattern = (SVGPatternElement)doc.GetElementsByTagName("pattern")[0];

        // Access the Width property (SVGAnimatedLength)
        SVGAnimatedLength widthAnim = pattern.Width;

        // The actual length value is stored in BaseVal
        var length = widthAnim.BaseVal;

        // Output the numeric value and its unit (e.g., "20px")
        Console.WriteLine($"Pattern width = {length.Value}{length.Unit}");
    }
}
