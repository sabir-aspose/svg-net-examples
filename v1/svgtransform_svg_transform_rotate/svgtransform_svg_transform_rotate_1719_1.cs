using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.DataTypes;   // SVGTransform, SVGTransformList, etc.

class RotateDemo
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Add a simple rectangle that we will rotate
        var rect = (SVGRectElement)doc.CreateElementNS(SVGNamespace.SVG, "rect");
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "orange");
        doc.RootElement.AppendChild(rect);

        // 3. Create a new SVGTransform and set it to a rotate(45, 70, 45)
        SVGTransform rotateTransform = doc.CreateSVGTransform();
        // Use the constant only for illustration – the SetRotate method actually
        // changes the internal type to SVG_TRANSFORM_ROTATE.
        rotateTransform.SetRotate(45f, 70f, 45f);   // angle, cx, cy

        // 4. Add the transform to the element’s transform list
        SVGTransformList list = rect.Transform.AnimVal;   // animVal is the live list
        list.AppendItem(rotateTransform);

        // 5. Save the SVG so you can see the result
        doc.Save("rotated_rectangle.svg");
        Console.WriteLine("SVG saved – rectangle rotated 45° around (70,45).");
    }
}
