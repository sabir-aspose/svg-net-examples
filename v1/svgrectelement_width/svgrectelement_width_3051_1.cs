using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load an SVG file that contains a <rect id="myRect"> element
        var doc = new SVGDocument("sample.svg");

        // Find the rectangle by its id (any other selector works as well)
        var rect = (SVGRectElement)doc.GetElementById("myRect");

        // Read the width attribute via the Width property
        SVGAnimatedLength widthAnim = rect.Width;

        // The base (static) value of the animated length
        // (ToString() prints the numeric value together with its unit, e.g. "200px")
        Console.WriteLine($"Rectangle width = {widthAnim.BaseVal}");
    }
}
