using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Filters;   // contains SVGFEComponentTransferElement

class Program
{
    static void Main()
    {
        // 1. Load an SVG file that contains a <feComponentTransfer> element.
        //    (Assume the file has an element like: <feComponentTransfer id="comp" width="120px" …/>)
        using (SVGDocument doc = new SVGDocument("filter.svg"))
        {
            // 2. Find the element by its id.
            SVGElement element = doc.GetElementById("comp");
            if (element is SVGFEComponentTransferElement compTransfer)
            {
                // 3. Read the Width property (SVGAnimatedLength).
                SVGAnimatedLength animatedWidth = compTransfer.Width;

                // The animated length holds a base value (the static value from the attribute).
                // The BaseVal property is part of SVGAnimatedLength in Aspose.SVG.
                SVGLength baseLength = animatedWidth.BaseVal;

                // 4. Output the numeric value and its unit.
                Console.WriteLine($"Width value : {baseLength.Value}");
                Console.WriteLine($"Width unit  : {baseLength.UnitType}");
            }
            else
            {
                Console.WriteLine("Element with id='comp' is not a feComponentTransfer.");
            }
        }
    }
}
