using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load an SVG document that contains a <circle> element
        var doc = new SVGDocument("sample.svg");

        // Find the first <circle> element in the document
        var circleNode = doc.GetElementsByTagName("circle")[0] as SVGCircleElement;
        if (circleNode == null)
        {
            Console.WriteLine("No <circle> element found.");
            return;
        }

        // Access the 'cy' attribute via the Cy property
        SVGAnimatedLength cyAnimated = circleNode.Cy;

        // The base (non‑animated) value is stored in the BaseVal property
        // (SVGAnimatedLength implements the ILength interface)
        double cyValue = cyAnimated.BaseVal.Value;   // value in the unit specified (default px)

        Console.WriteLine($"Circle centre Y (cy) = {cyValue} {cyAnimated.BaseVal.UnitType}");
    }
}
