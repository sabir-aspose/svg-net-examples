using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.DataTypes;          // SVGTransform, SVGTransformList, etc.

class SkewYDemo
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a simple rectangle that we will skew.
        var rect = doc.CreateElementNS(SVGNamespace.SVG, "rect");
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "60");
        rect.SetAttribute("fill", "orange");
        doc.RootElement.AppendChild(rect);

        // 3. Create a new SVGTransform and set it to a skewY of 30°.
        var skewTransform = new SVGTransform();
        skewTransform.SetSkewY(30f);               // <-- uses SVGTransform.SVG_TRANSFORM_SKEWY internally

        // 4. Attach the transform to the rectangle’s “transform” attribute.
        var transformList = rect.Transform.BaseVal;   // SVGTransformList
        transformList.AppendItem(skewTransform);

        // 5. Save the result.
        doc.Save("skewY_example.svg");
        Console.WriteLine("SVG saved – open skewY_example.svg to see the sheared rectangle.");
    }
}
