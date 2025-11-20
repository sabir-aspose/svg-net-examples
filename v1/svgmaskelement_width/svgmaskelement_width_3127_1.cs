using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // SVG DOM classes
using Aspose.Svg.Dom.Svg;      // SVG element classes

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains a <mask> element.
        //    (Replace the path with your own SVG file.)
        var doc = new SVGDocument(@"mask-example.svg");

        // 2. Find the first <mask> element in the document.
        //    The DOM API lets us query by tag name.
        var mask = (SVGMaskElement)doc.GetElementsByTagName("mask")[0];

        // 3. Read the Width property (SVGAnimatedLength) of the mask.
        SVGAnimatedLength widthAnimated = mask.Width;

        // 4. The animated length contains a base value (the static value).
        //    The BaseVal property is part of SVGAnimatedLength in Aspose.SVG.
        //    We can output its numeric value and its unit type.
        var baseLength = widthAnimated.BaseVal;
        Console.WriteLine($"Mask width = {baseLength.Value}{baseLength.UnitType}");
        // Example output: 50%
    }
}
