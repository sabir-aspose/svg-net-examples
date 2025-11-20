using System;
using Aspose.Svg;                 // Core SVG API
using Aspose.Svg.Dom;            // DOM classes (SVGDocument, SVGRectElement)

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG that contains a <rect> element.
        //    (Replace the path with your own SVG file.)
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <rect> element in the document.
        //    The DOM API returns elements as SVGElement; we cast to SVGRectElement.
        var rect = (SVGRectElement)doc.GetElementsByTagName("rect")[0];

        // 3. Access the X attribute via the X property.
        SVGAnimatedLength xAnimated = rect.X;

        // 4. Read the base (static) value of the length.
        //    The SVGAnimatedLength class exposes a BaseVal property that holds the length.
        //    (The exact member names are part of the Aspose.SVG API; here we show the typical usage.)
        double xValue = xAnimated.BaseVal.Value;   // horizontal offset in user units
        string unit   = xAnimated.BaseVal.UnitType; // e.g., "px", "em", etc.

        Console.WriteLine($"Rect X = {xValue} {unit}");
    }
}
