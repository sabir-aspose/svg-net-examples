using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a clipped element.
        // Example SVG fragment:
        // <svg width="300" height="200">
        //   <rect id="r1" width="250" height="150"
        //         style="clip: rect(10px, 200px, 150px, 20px);" />
        // </svg>
        var doc = new SVGDocument("sample.svg");

        // Find the element we are interested in.
        var rectElement = (SVGRectElement)doc.GetElementById("r1");

        // The style property "clip" is stored as a Rect object.
        // Cast the CSS value to Rect.
        var clipRect = (Rect)rectElement.GetStyleProperty("clip");

        // Read the left side of the rect().
        CSSPrimitiveValue leftValue = clipRect.Left;

        // The primitive value holds the numeric part and the unit.
        // For demonstration we just output the raw value.
        Console.WriteLine($"Clip left = {leftValue}");
    }
}
