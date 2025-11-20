using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class RectValueDemo
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SvgDocument("example.svg");

        // Get the root element (or any element that has a CSS property with a rect() value)
        var element = doc.RootElement;

        // Access the computed style declaration
        CSSStyleDeclaration style = element.GetComputedStyle();

        // Obtain the CSSPrimitiveValue for a property that may contain a rect() value,
        // e.g., "clip-path"
        CSSPrimitiveValue prim = (CSSPrimitiveValue)style.GetPropertyCSSValue("clip-path");

        // Check the primitive type before calling a specific getter
        if (prim.PrimitiveType == /* constant that represents a RECT value */)
        {
            // When the API is available you would call:
            // var rect = prim.GetRectValue();
            // // rect would contain the four numbers (top, right, bottom, left)
        }
    }
}
