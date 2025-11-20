using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <feOffset> element.
        // (Replace "sample.svg" with the path to your file.)
        SvgDocument doc = new SvgDocument("sample.svg");

        // Find the first <feOffset> element in the document.
        // GetElementsByTagName returns a collection of generic SvgElement objects.
        var feOffset = (SVGFEOffsetElement)doc.RootElement
                                            .GetElementsByTagName("feOffset")[0];

        // Access the Dx property – it is an SVGAnimatedNumber.
        SVGAnimatedNumber dxAnimated = feOffset.Dx;

        // The animated number can be inspected via its ToString() implementation
        // (or by accessing its BaseVal / AnimVal members if you need the raw float).
        Console.WriteLine($"<feOffset> dx attribute = {dxAnimated}");
    }
}
