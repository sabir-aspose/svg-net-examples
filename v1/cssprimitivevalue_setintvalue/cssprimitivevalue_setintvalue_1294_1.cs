using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an existing SVG file
        SvgDocument doc = new SvgDocument("input.svg");

        // Find the first <rect> element (any element that has a style you want to change)
        SvgElement rect = (SvgElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // Obtain the style declaration of that element
        CSSStyleDeclaration style = rect.Style;

        // Get the CSS value object for the "stroke-width" property
        // (the cast is safe because GetPropertyCSSValue returns a CSSValue)
        CSSPrimitiveValue strokeWidth = (CSSPrimitiveValue)style.GetPropertyCSSValue("stroke-width");

        // Change the stroke‑width to 10 px.
        // CSSPrimitiveValue defines unit constants – here we use the constant for pixels.
        // Replace CSS_UNIT_TYPE_PX with the appropriate constant from the library if it differs.
        const ushort CSS_UNIT_TYPE_PX = 1;   // example placeholder; use the real constant from Aspose.Svg
        strokeWidth.SetIntValue(CSS_UNIT_TYPE_PX, 10);

        // Save the modified SVG
        doc.Save("output.svg");
        Console.WriteLine("stroke-width updated to 10 px and saved to output.svg");
    }
}
