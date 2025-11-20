using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGTransform, SVGTransformList

class Program
{
    static void Main()
    {
        // 1. Create a new SVGTransform instance.
        SVGTransform skewY = new SVGTransform();

        // 2. Set it to a Y‑skew of 30 degrees.
        skewY.SetSkewY(30f);               // angle in degrees

        // 3. Verify the type (SVG_TRANSFORM_SKEWY = 5 according to the spec).
        Console.WriteLine($"Transform type: {skewY.Type}");

        // 4. Add the transform to a list (as you would assign to an element).
        SVGTransformList list = new SVGTransformList();
        list.AppendItem(skewY);

        // 5. Show the textual representation that would appear in the SVG markup.
        Console.WriteLine($"SVG transform string: {list.ToString()}");
    }
}
