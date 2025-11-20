using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a filter with a primitive element.
        var doc = new SVGDocument("filter-example.svg");

        // 2. Find the first filter primitive element (e.g., <feBlend>).
        //    All filter primitives implement ISVGFilterPrimitiveStandardAttributes.
        var feBlend = doc.RootElement
                         .GetElementsByTagName("feBlend")[0] as ISVGFilterPrimitiveStandardAttributes;

        if (feBlend == null)
        {
            Console.WriteLine("No <feBlend> element found.");
            return;
        }

        // 3. Access the X attribute (horizontal offset) of the primitive.
        //    X is an SVGAnimatedLength – we read its base value.
        SVGAnimatedLength xAnimated = feBlend.X;
        // The base value is a Length object; its numeric value can be obtained via .Value.
        // (The Length class is part of the Aspose.SVG DOM; here we only read the value.)
        Console.WriteLine($"<feBlend> X attribute = {xAnimated.BaseVal.Value}{xAnimated.BaseVal.UnitType}");

        // 4. (Optional) If you need to change the value, you would modify the BaseVal.
        //    Example – move the primitive 10 px to the right:
        // xAnimated.BaseVal.Value = xAnimated.BaseVal.Value + 10;
        // xAnimated.BaseVal.UnitType = SVGLengthUnitType.Px;   // keep the same unit

        // 5. Save the document (if you changed the value).
        // doc.Save("filter-modified.svg");
    }
}
