using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file.
        var doc = new SVGDocument("input.svg");

        // 2. Get the first <rect> element (any element works).
        var rect = (SvgRectElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // 3. Obtain the CSSStyleDeclaration for the element.
        //    (the property is called 'Style' in the DOM API)
        var style = rect.Style;

        // 4. Get the CSSValue for the "fill" property.
        CSSValue fillValue = style.GetPropertyCSSValue("fill");

        // 5. Read the current fill colour.
        Console.WriteLine("Original fill: " + fillValue.CSSText);

        // 6. Change the fill colour to blue.
        fillValue.CSSText = "blue";

        // 7. Save the modified SVG.
        doc.Save("output.svg");
    }
}
