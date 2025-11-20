using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.DataTypes;   // SVGTransform, SVGMatrix, etc.

class SkewXDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a simple rectangle (100×50) at (20,20)
        var rect = doc.CreateElementNS(SVGDocument.SVG_NAMESPACE, "rect");
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "orange");
        doc.RootElement.AppendChild(rect);

        // 3. Build a skewX transform (30 degrees)
        var skew = new SVGTransform();               // default type = UNKNOWN
        skew.SetSkewX(30f);                           // -> type becomes SVG_TRANSFORM_SKEWX

        // 4. Verify the type constant (optional)
        Console.WriteLine("Transform type constant: " +
                          SVGTransform.SVG_TRANSFORM_SKEWX);   // 0x?? (ushort)

        // 5. Inspect the matrix that represents the skew
        SVGMatrix m = skew.Matrix;
        Console.WriteLine("Resulting matrix:");
        Console.WriteLine($"a={m.A}, b={m.B}, c={m.C}, d={m.D}, e={m.E}, f={m.F}");

        // 6. Attach the transform to the rectangle
        //    (the Transform property returns an SVGAnimatedTransformList)
        rect.Transform.BaseVal.AppendItem(skew);

        // 7. Save the SVG file
        doc.Save("skewX_demo.svg");
        Console.WriteLine("SVG saved as 'skewX_demo.svg'.");
    }
}
