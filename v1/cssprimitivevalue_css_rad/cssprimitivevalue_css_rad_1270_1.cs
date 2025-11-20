using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains an element with a rotation expressed in radians.
        // <svg><g id="rotated" transform="rotate(1.5708rad)"/></svg>
        SvgDocument doc = new SvgDocument("sample.svg");

        // Get the element whose rotation we want to read.
        SvgElement g = doc.GetElementById("rotated");

        // Obtain the CSS style declaration for the element.
        // (The CSSStyleDeclaration is returned by the GetPropertyCSSValue method of the element’s style.)
        CSSStyleDeclaration style = g.GetStyle();               // <-- confirmed API: element style
        CSSPrimitiveValue angleValue = style.GetPropertyCSSValue("rotate"); // confirmed method

        // The primitive type should be an angle; read it as radians.
        float angleInRad = angleValue.GetFloatValue(CSSPrimitiveValue.CSS_RAD);

        Console.WriteLine($"Rotation angle (radians) = {angleInRad}");
    }
}
