using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains an internal <style> element
        var doc = new SVGDocument("input.svg");

        // Get the CSS view of the document
        IDocumentCSS cssDoc = doc as IDocumentCSS;
        if (cssDoc == null) return;

        // The document may contain one or more style sheets
        ICSSStyleSheet styleSheet = cssDoc.StyleSheets[0];

        // Iterate over all CSS rules in the sheet
        foreach (ICSSRule rule in styleSheet.CssRules)
        {
            // We are interested only in style rules (selector + declaration block)
            if (rule is ICSSStyleRule styleRule)
            {
                Console.WriteLine($"Selector: {styleRule.SelectorText}");

                // Access the declaration block via the Style property
                ICSSStyleDeclaration decl = styleRule.Style;

                // Show the original CSS text
                Console.WriteLine($"  Original: {decl.CSSText}");

                // Example: change the fill colour for every rule that targets a <rect>
                if (styleRule.SelectorText.Contains("rect"))
                {
                    // Replace the whole declaration block (the parser will re‑parse it)
                    decl.CSSText = "fill: blue; stroke: black; stroke-width: 2";
                    Console.WriteLine($"  Modified: {decl.CSSText}");
                }
            }
        }

        // Save the modified SVG
        doc.Save("output.svg");
    }
}
