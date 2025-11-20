using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains a <rect id="r1" width="75%"/>
        var doc = new SvgDocument();
        doc.Load("example.svg");

        // 2. Find the rectangle by its id.
        SvgElement rect = doc.GetElementById("r1");
        if (rect == null)
        {
            Console.WriteLine("Rectangle not found.");
            return;
        }

        // 3. Get the CSS value object for the "width" property.
        //    The returned object implements ICssValue; we cast it to CSSPrimitiveValue.
        ICssValue cssValue = rect.GetPropertyValue("width");
        CSSPrimitiveValue primitive = cssValue as CSSPrimitiveValue;

        // 4. Verify that the primitive type is a percentage.
        if (primitive != null &&
            primitive.PrimitiveType == CSSPrimitiveValue.CSS_PERCENTAGE)
        {
            // 5. Retrieve the numeric part of the percentage.
            float percent = primitive.GetFloatValue();   // returns 75.0
            Console.WriteLine($"Rectangle width = {percent}%");
        }
        else
        {
            Console.WriteLine("Width is not expressed as a percentage.");
        }
    }
}
