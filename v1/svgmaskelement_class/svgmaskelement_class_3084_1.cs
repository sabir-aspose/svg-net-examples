using System;
using Aspose.Svg;                     // Core Aspose.SVG namespace
using Aspose.Svg.Dom;                // DOM classes
using Aspose.Svg.Dom.Svg;            // SVG‑specific DOM classes

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains a <mask> element.
        var doc = new SVGDocument("input.svg");

        // 2. Locate the first <mask> element.
        //    GetElementsByTagName returns a NodeList; we cast the first node.
        var maskNode = doc.GetElementsByTagName("mask")[0] as SVGMaskElement;

        if (maskNode != null)
        {
            // 3. The X and Y properties are SVGAnimatedLength objects.
            //    Their BaseVal gives the actual length value (in user units).
            double maskX = maskNode.X.BaseVal.Value;
            double maskY = maskNode.Y.BaseVal.Value;

            Console.WriteLine($"Mask position – x: {maskX}, y: {maskY}");
        }
        else
        {
            Console.WriteLine("No <mask> element found in the SVG.");
        }
    }
}
