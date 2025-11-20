using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // 1. Create a fresh SVGTransform instance
        SVGTransform scaleTransform = new SVGTransform();

        // 2. Set a non‑uniform scale: 2× in X, 0.5× in Y
        scaleTransform.SetScale(2.0f, 0.5f);

        // 3. Inspect the resulting type and matrix (optional, just for demo)
        Console.WriteLine($"Transform type : {scaleTransform.Type}");   // SVG_TRANSFORM_SCALE
        Console.WriteLine($"Matrix values  : {scaleTransform.Matrix}");

        // 4. (Typical usage) – attach the transform to an element.
        //    Here we create a simple SVG document with a rectangle and apply the scale.
        SVGDocument doc = new SVGDocument();
        var rect = (SVGRectElement)doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "steelblue");

        // Append the prepared transform to the rectangle's transform list
        rect.Transform.BaseVal.AppendItem(scaleTransform);

        // Add the rectangle to the SVG root and save the file
        doc.RootElement.AppendChild(rect);
        doc.Save("scaled_rectangle.svg");
    }
}
