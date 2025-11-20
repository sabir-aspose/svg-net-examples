using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <style> element.
        //    (The file can be any SVG; the example assumes it has at least one CSS rule.)
        var doc = new SvgDocument("example.svg");

        // 2. Obtain the first style sheet attached to the document.
        //    SvgDocument implements IDocumentCSS, which exposes the StyleSheets collection.
        var styleSheet = doc.StyleSheets[0];                 // ICSSStyleSheet

        // 3. From the style sheet get the first rule (a CSSStyleRule).
        var cssRule = (ICSSStyleRule)styleSheet.CssRules[0]; // ICSSStyleRule

        // 4. The rule’s declaration block is exposed through the Style property.
        ICSSStyleDeclaration decl = cssRule.Style;          // ICSSStyleDeclaration

        // 5. Use Length to find out how many properties are explicitly set.
        int propertyCount = decl.Length;

        Console.WriteLine($"Selector: {cssRule.SelectorText}");
        Console.WriteLine($"Number of explicit CSS properties: {propertyCount}");

        // Optional: enumerate the property names (ICSSStyleDeclaration implements IEnumerable<string>)
        Console.WriteLine("Properties:");
        foreach (string name in decl)
        {
            Console.WriteLine($"  {name}: {decl.GetPropertyValue(name)}");
        }
    }
}
