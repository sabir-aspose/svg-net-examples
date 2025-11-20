using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load an SVG file (or any SVG string)
        var doc = new SVGDocument(@"sample.svg");

        // SVG namespace used by most SVG elements
        const string svgNs = "http://www.w3.org/2000/svg";

        // Get all <rect> elements in the SVG namespace
        HTMLCollection rects = doc.GetElementsByTagNameNS(svgNs, "rect");

        // Iterate through the collection
        foreach (Element elem in rects)
        {
            // Cast to SvgRectElement to access SVG‑specific properties (optional)
            var rect = elem as SvgRectElement;
            if (rect != null)
            {
                Console.WriteLine(
                    $"Rect – x:{rect.X.BaseVal.Value}, y:{rect.Y.BaseVal.Value}, " +
                    $"width:{rect.Width.BaseVal.Value}, height:{rect.Height.BaseVal.Value}");
            }
        }
    }
}
