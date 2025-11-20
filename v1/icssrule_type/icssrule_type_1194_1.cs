using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains an internal <style> element.
        var doc = new SVGDocument("sample.svg");

        // The document implements IDocumentCSS – it gives access to the CSS view.
        // (IDocumentCSS is part of the Aspose.SVG DOM; the property name is taken from the docs.)
        var cssDoc = (IDocumentCSS)doc;

        // The style sheet that belongs to the document.
        ICSSStyleSheet styleSheet = cssDoc.StyleSheets[0];

        // Iterate over every rule in the sheet.
        foreach (ICSSRule rule in styleSheet.CssRules)   // CssRules returns an ICSSRuleList
        {
            short type = rule.Type;   // <-- the property we are interested in

            // 1 = STYLE_RULE (the spec value); any other value is treated as unknown here.
            if (type == 1) // STYLE_RULE
            {
                // Cast to the concrete interface that gives access to selector and declarations.
                var styleRule = rule as ICSSStyleRule;
                if (styleRule != null)
                {
                    Console.WriteLine("Style rule:");
                    Console.WriteLine($"  Selector : {styleRule.SelectorText}");
                    Console.WriteLine($"  Decls    : {styleRule.Style.CSSText}");
                }
            }
            else
            {
                // Unrecognised or at‑rule – use the unknown‑rule interface.
                var unknown = rule as ICSSUnknownRule;
                if (unknown != null)
                {
                    Console.WriteLine("Unknown rule:");
                    Console.WriteLine($"  Text : {unknown.CSSText}");
                }
                else
                {
                    Console.WriteLine($"Other rule type ({type}) – not handled in this demo.");
                }
            }
        }
    }
}
