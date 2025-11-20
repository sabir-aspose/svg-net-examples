using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;          // contains ICSSStyleRule, ICSSStyleDeclaration, etc.

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains an internal <style> element.
        //    (Any SVG with CSS works – here we assume the file exists.)
        var svgDocument = new SVGDocument("sample.svg");

        // 2. The document implements IDocumentCSS, which gives access to the
        //    combined CSS style sheet (inline + external).  We cast to that
        //    interface to reach the rule list.
        var cssDocument = (IDocumentCSS)svgDocument;
        var styleSheet = cssDocument.StyleSheets[0];          // first style sheet

        // 3. Iterate over the rules and pick only the style rules.
        foreach (ICSSRule rule in styleSheet.CssRules)
        {
            if (rule is ICSSStyleRule styleRule)
            {
                // 4. Read the selector text.
                string selector = styleRule.SelectorText;
                Console.WriteLine($"Selector: {selector}");

                // 5. Optionally, read the declaration block.
                ICSSStyleDeclaration decl = styleRule.Style;
                Console.WriteLine($"  Declarations: {decl.CSSText}");
            }
        }
    }
}
