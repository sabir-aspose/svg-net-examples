using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.DataTypes;          // SVGTransform, SVGTransformList, etc.

class ScaleDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a simple rectangle that we will scale
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "80");
        rect.SetAttribute("height", "40");
        rect.SetAttribute("fill", "orange");
        doc.RootElement.AppendChild(rect);

        // 3. Obtain the element’s transform list (creates one if missing)
        var transformList = rect.Transform.AnimVal;   // type: SVGTransformList

        // 4. Create a new SVGTransform, set it to a scale of 2 × 1.5
        var scaleTransform = new SVGTransform();
        scaleTransform.SetScale(2.0f, 1.5f);          // sx = 2, sy = 1.5

        // 5. Append the scale transform to the list
        transformList.AppendItem(scaleTransform);

        // 6. Save the result (optional – just to see the output)
        doc.Save("scaled_rectangle.svg");
        Console.WriteLine("SVG saved – rectangle scaled by 2× horizontally and 1.5× vertically.");
    }
}
