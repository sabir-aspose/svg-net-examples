using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;   // contains SVGMaskElement and SVGAnimatedLength

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <mask> element.
        //    (Assume the file “mask‑example.svg” has a mask with id="myMask".)
        using (var document = new SVGDocument("mask-example.svg"))
        {
            // 2. Find the mask element by its id.
            var mask = (SVGMaskElement)document.GetElementById("myMask");
            if (mask == null)
            {
                Console.WriteLine("Mask element not found.");
                return;
            }

            // 3. Read the Y attribute via the Y property.
            SVGAnimatedLength yAttr = mask.Y;

            // 4. The animated length has a BaseVal that holds the actual length value.
            //    (BaseVal is part of SVGAnimatedLength in Aspose.SVG.)
            var baseLength = yAttr.BaseVal;

            // 5. Output the value and its unit type.
            Console.WriteLine($"Mask Y = {baseLength.Value} (unit type = {baseLength.UnitType})");
        }
    }
}
