using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document.
        var doc = new SVGDocument("sample.svg");

        // 2. Get the first <rect> element (any element that has a style you want to change).
        var rect = (SVGRectElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // 3. The element’s style is exposed through the CSSStyleDeclaration interface.
        //    (SVGElement implements ICSSStyleDeclaration.)
        ICSSStyleDeclaration style = rect.Style;

        // 4. Retrieve the CSSValue object for the “fill” property.
        CSSValue fillValue = style.GetPropertyCSSValue("fill");

        // 5. Read the current computed value.
        Console.WriteLine("Original fill: " + fillValue.CSSText);

        // 6. Change the fill colour by setting CSSText.
        fillValue.CSSText = "green";

        // 7. Verify the change.
        Console.WriteLine("Updated fill: " + fillValue.CSSText);

        // 8. Save the modified SVG.
        doc.Save("sample_modified.svg");
    }
}
