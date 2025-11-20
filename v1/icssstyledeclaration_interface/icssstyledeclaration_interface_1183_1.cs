using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG document that contains an internal <style> element
        var doc = new SVGDocument("sample.svg");

        // Get the first CSS style sheet attached to the document
        IDocumentCSS docCss = (IDocumentCSS)doc;
        ICSSStyleSheet styleSheet = docCss.StyleSheets[0];

        // Iterate over all CSS rules in the sheet
        foreach (ICSSRule rule in styleSheet.CSSRules)
        {
            // We are interested only in style rules (selector + declaration block)
            if (rule is ICSSStyleRule styleRule)
            {
                Console.WriteLine($"Selector: {styleRule.SelectorText}");

                // The declaration block of the rule
                ICSSStyleDeclaration decl = styleRule.Style;

                // Show the original CSS text
                Console.WriteLine($"  Original: {decl.CSSText}");

                // Change a property – here we replace the whole block
                // (the parser will keep any other existing properties)
                decl.CSSText = "fill:#00ff00; stroke:#000000;";

                Console.WriteLine($"  Modified: {decl.CSSText}");
            }
        }

        // Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
