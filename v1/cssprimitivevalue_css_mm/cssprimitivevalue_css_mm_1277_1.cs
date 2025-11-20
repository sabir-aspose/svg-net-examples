using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load a simple SVG that contains a length expressed in millimetres
        // <svg width="100mm" height="50mm"><rect width="80mm" height="30mm" fill="red"/></svg>
        var doc = new SVGDocument("sample.svg");

        // Get the root <svg> element
        var svgRoot = (SvgSvgElement)doc.RootElement;

        // Obtain the CSS style declaration of the element
        CSSStyleDeclaration style = svgRoot.GetStyle();

        // Retrieve the CSS value for the "width" property
        CSSPrimitiveValue widthValue = (CSSPrimitiveValue)style.GetPropertyCSSValue("width");

        // Check that the primitive type is millimetres
        if (widthValue.PrimitiveType == CSSPrimitiveValue.CSS_MM)
        {
            // Get the numeric value (float) expressed in mm
            float widthInMm = widthValue.GetFloatValue(CSSPrimitiveValue.CSS_MM);
            Console.WriteLine($"SVG width = {widthInMm} mm");
        }
        else
        {
            Console.WriteLine("The width is not expressed in millimetres.");
        }
    }
}
