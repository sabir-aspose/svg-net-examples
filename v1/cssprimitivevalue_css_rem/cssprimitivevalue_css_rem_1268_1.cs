using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG document that contains a style using rem units
        // (for the demo we create a simple SVG in‑memory)
        var svg = new SvgDocument();
        var rect = svg.CreateElement("rect") as SvgRectElement;
        rect.SetAttribute("width", "10rem");   // width expressed in rem
        rect.SetAttribute("height", "5rem");
        svg.RootElement.AppendChild(rect);

        // Get the computed style for the rectangle
        var style = rect.GetComputedStyle();

        // Retrieve the CSS value for the "width" property
        CSSPrimitiveValue widthValue = style.GetPropertyCSSValue("width") as CSSPrimitiveValue;

        // Verify that the value is expressed in rem
        if (widthValue != null && widthValue.PrimitiveType == CSSPrimitiveValue.CSS_REM)
        {
            // Obtain the numeric part (e.g., 10.0 for "10rem")
            float widthInRem = widthValue.GetFloatValue();   // returns the float value
            Console.WriteLine($"Width = {widthInRem} rem");
        }
        else
        {
            Console.WriteLine("Width is not expressed in rem.");
        }
    }
}
