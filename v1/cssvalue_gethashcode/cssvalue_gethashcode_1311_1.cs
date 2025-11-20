using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains CSSValue, ICSSStyleDeclaration, etc.

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (replace with your own file path)
        var doc = new SvgDocument("example.svg");

        // 2. Find the first <rect> element that has an inline style attribute
        var rect = (SvgElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // 3. Parse the style attribute into a CSS style declaration
        //    (the constructor of CSSStyleDeclaration accepts a CSS text string)
        var styleDecl = new CSSStyleDeclaration(rect.GetAttribute("style"));

        // 4. Retrieve the CSSValue for the 'fill' property
        CSSValue fillValue = styleDecl.GetPropertyCSSValue("fill");

        // 5. Use GetHashCode() – suitable for hash tables, dictionaries, etc.
        int hash = fillValue.GetHashCode();

        // 6. Show the CSS text and its hash code
        Console.WriteLine($"CSS value for 'fill' : {fillValue.CSSText}");
        Console.WriteLine($"Hash code            : {hash}");
    }
}
