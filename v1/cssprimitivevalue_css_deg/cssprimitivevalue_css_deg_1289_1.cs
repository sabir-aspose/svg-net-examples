using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class CssDegDemo
{
    static void Main()
    {
        // 1. Load a simple SVG that contains a <rect> element.
        var svgDoc = new SVGDocument();
        svgDoc.LoadSvg(@"example.svg");               // <-- your SVG file path

        // 2. Find the first <rect> element.
        var rect = (SVGRectElement)svgDoc.GetElementsByTagName("rect")[0];

        // 3. Get the style declaration for the element.
        CSSStyleDeclaration style = rect.Style;

        // 4. Read the current value of the "transform" property (if present).
        //    The property may contain a rotate(...) function.
        var cssValue = style.GetPropertyCSSValue("transform");
        if (cssValue != null && cssValue.PrimitiveType == CSSPrimitiveValue.CSS_STRING)
        {
            string current = cssValue.GetStringValue();
            Console.WriteLine($"Current transform: {current}");
        }

        // 5. Create a new CSSPrimitiveValue that represents "45deg".
        //    The SetStringValue method expects the unit‑type constant and the raw string.
        var newValue = (CSSPrimitiveValue)svgDoc.CreateCssPrimitiveValue();
        // The constant CSS_DEG is defined in the same class as the other unit constants.
        // Replace `CSS_DEG` with the actual constant name if it differs.
        newValue.SetStringValue(CSSPrimitiveValue.CSS_DEG, "45deg");

        // 6. Assign the new value to the "transform" property.
        style.SetProperty("transform", newValue, true);

        // 7. Save the modified SVG.
        svgDoc.Save(@"example_modified.svg");
        Console.WriteLine("Rotation set to 45deg and SVG saved.");
    }
}
