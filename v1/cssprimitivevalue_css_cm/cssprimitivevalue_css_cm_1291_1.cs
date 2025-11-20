using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains a length expressed in centimetres.
        //    Example SVG content:
        //    <svg width="10cm" height="5cm" xmlns="http://www.w3.org/2000/svg"></svg>
        var doc = new SVGDocument("sample.svg");

        // 2. Get the root <svg> element.
        var root = doc.RootElement;

        // 3. Obtain the computed style declaration for the element.
        //    (The style object implements CSSStyleDeclaration.)
        var style = (CSSStyleDeclaration)root.GetComputedStyle();

        // 4. Retrieve the CSS value for the "width" property.
        //    The returned object implements CSSValue; we cast it to CSSPrimitiveValue.
        var widthCssValue = (CSSPrimitiveValue)style.GetPropertyCSSValue("width");

        // 5. Read the numeric value in centimetres.
        //    GetIntValue returns an integer; you can also use GetFloatValue if you need fractions.
        int widthInCm = widthCssValue.GetIntValue(CSSPrimitiveValue.CSS_CM);

        Console.WriteLine($"SVG width = {widthInCm} cm");
    }
}
