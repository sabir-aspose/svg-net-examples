using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load a simple SVG that contains a rectangle with a fill colour.
        var doc = new SVGDocument("sample.svg");          // <-- your SVG file
        var rect = (SvgRectElement)doc.RootElement.FirstChild; // first <rect>

        // Get the CSS style declaration of the element.
        CSSStyleDeclaration style = rect.Style;

        // Obtain the CSS value for the "fill" property.
        CSSPrimitiveValue fillValue = (CSSPrimitiveValue)style.GetPropertyCSSValue("fill");

        // Verify that the value really is an RGB colour.
        if (fillValue.PrimitiveType == CSSPrimitiveValue.CSS_RGBCOLOR)
        {
            // Retrieve the RGBColor object.
            RGBColor rgb = fillValue.GetRGBColorValue();

            // Each component is itself a CSSPrimitiveValue (numeric).
            int r = (int)rgb.Red.GetFloatValue();   // 0‑255
            int g = (int)rgb.Green.GetFloatValue(); // 0‑255
            int b = (int)rgb.Blue.GetFloatValue();  // 0‑255
            int a = (int)rgb.Alpha.GetFloatValue(); // 0‑255 (opacity)

            Console.WriteLine($"Fill colour = R:{r} G:{g} B:{b} A:{a}");
        }
        else
        {
            Console.WriteLine("The 'fill' property is not an RGB colour.");
        }
    }
}
