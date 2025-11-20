using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <feDropShadow> element.
        //    (Replace "sample.svg" with your own file.)
        SVGDocument doc = new SVGDocument("sample.svg");

        // 2. Find the first <feDropShadow> element in the document.
        //    GetElementsByTagName returns a NodeList; we cast the first item.
        var dropShadowNode = doc.GetElementsByTagName("feDropShadow")[0] as SVGFEDropShadowElement;
        if (dropShadowNode == null)
        {
            Console.WriteLine("No <feDropShadow> element found.");
            return;
        }

        // 3. Access the Dx property – it is an SVGAnimatedNumber.
        SVGAnimatedNumber dxAnimated = dropShadowNode.Dx;

        // 4. Read the current (base) value of the horizontal offset.
        //    The AnimatedNumber interface exposes the BaseVal property.
        float dxValue = dxAnimated.BaseVal;

        Console.WriteLine($"Horizontal offset (dx) of the drop‑shadow = {dxValue}");
    }
}
