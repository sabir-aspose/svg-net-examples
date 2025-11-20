using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG document (replace with your own file)
        var doc = new SVGDocument("sample.svg");

        // Find an element that has a rect‑type CSS property.
        // Here we use the first <rect> element just for illustration.
        var element = (SVGRectElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // Obtain the CSS property that stores a rect value.
        // For a clipping rectangle the property name is "clip".
        CSSPrimitiveValue cssValue = element.Style.GetProperty("clip");

        // Convert the CSSPrimitiveValue to a Rect object.
        Rect rect = cssValue.GetRectValue();

        // Access the right side of the rect.
        CSSPrimitiveValue rightSide = rect.Right;

        // Show the raw value (e.g. "120px"). The exact way to read the value
        // depends on the CSSPrimitiveValue implementation; here we just print it.
        Console.WriteLine($"Right side of the rect = {rightSide}");
    }
}
