using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;   // contains SVGMaskElement, SVGAnimatedLength, etc.

class Program
{
    static void Main()
    {
        // 1. Load an SVG file that contains a <mask> element.
        var doc = new SVGDocument("sample.svg");

        // 2. Locate the first <mask> element in the document.
        //    GetElementsByTagName returns a collection of generic SVGElement objects.
        var maskElement = (SVGMaskElement)doc.GetElementsByTagName("mask")[0];

        // 3. Access the Height property – it is an SVGAnimatedLength.
        SVGAnimatedLength heightAnimated = maskElement.Height;

        // 4. The SVGAnimatedLength object holds the actual length value.
        //    The BaseVal property contains the static (non‑animated) value.
        //    Its Value field is expressed in the current user‑unit system.
        float heightInUserUnits = heightAnimated.BaseVal.Value;

        Console.WriteLine($"Mask height = {heightInUserUnits} user units");
    }
}
