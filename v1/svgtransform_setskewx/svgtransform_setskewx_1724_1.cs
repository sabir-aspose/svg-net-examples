using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Add a simple rectangle that we will skew
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "60");
        rect.SetAttribute("fill", "steelblue");
        doc.RootElement.AppendChild(rect);

        // 3. Build a transform list and add a SkewX transform (30°)
        var skewTransform = new SVGTransform();          // empty transform
        skewTransform.SetSkewX(30f);                     // ← the API we are demonstrating

        var transformList = new SVGTransformList();      // list of transforms
        transformList.AppendItem(skewTransform);        // add the skew to the list

        // 4. Apply the transform list to the rectangle
        rect.SetAttribute("transform", transformList.ToString());

        // 5. Save the result (optional – just to see the output)
        doc.Save("skewed_rectangle.svg");
    }
}
