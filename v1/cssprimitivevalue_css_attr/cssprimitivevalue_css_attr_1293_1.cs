using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG document (or create one)
        var svgDoc = new SVGDocument();
        var rect = (SVGRectElement)svgDoc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "80");
        rect.SetAttribute("height", "80");
        svgDoc.RootElement.AppendChild(rect);

        // 2. Obtain the style declaration of the element
        CSSStyleDeclaration style = rect.Style;

        // 3. Set a CSS property to an attribute‑function value
        //    Example: fill: attr(data-color);
        style.SetProperty("fill", "attr(data-color)", string.Empty);

        // 4. Retrieve the CSSPrimitiveValue for the "fill" property
        CSSPrimitiveValue fillValue = (CSSPrimitiveValue)style.GetPropertyCSSValue("fill");

        // 5. Verify that the primitive type is CSS_ATTR
        if (fillValue.PrimitiveType == CSSPrimitiveValue.CSS_ATTR)
        {
            // 6. Read the string representation (the attribute function)
            string attrFunction = fillValue.GetStringValue();
            Console.WriteLine($"fill property is an attribute function: {attrFunction}");
        }
        else
        {
            Console.WriteLine("fill property is not an attribute function.");
        }

        // 7. (Optional) Change the attribute function
        fillValue.SetStringValue(CSSPrimitiveValue.CSS_ATTR, "attr(data-new-color)");
        Console.WriteLine($"Updated fill property: {fillValue.GetStringValue()}");
    }
}
