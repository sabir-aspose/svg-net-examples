using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class CssVhDemo
{
    static void Main()
    {
        // 1. Load an SVG document.
        var doc = new SVGDocument("sample.svg");

        // 2. Locate the element that has a height expressed in vh.
        //    (Here we simply take the first <rect> element as an example.)
        var rect = (SVGRectElement)doc.GetElementsByTagName("rect")[0];

        // 3. Obtain the CSSStyleDeclaration for the element.
        CSSStyleDeclaration style = rect.Style;

        // 4. Get the CSSPrimitiveValue for the "height" property.
        CSSPrimitiveValue heightValue = (CSSPrimitiveValue)style.GetPropertyCSSValue("height");

        // 5. Read the numeric part (the “30” in “30vh”).
        int currentVh = heightValue.GetIntValue(CSSPrimitiveValue.CSS_VH);
        Console.WriteLine($"Current height: {currentVh}vh");

        // 6. Change the height to 50vh.
        //    SetFloatValue takes the unit type (CSS_VH) and the new numeric value.
        heightValue.SetFloatValue(CSSPrimitiveValue.CSS_VH, 50f);

        // 7. Save the modified SVG.
        doc.Save("sample_modified.svg");
    }
}
