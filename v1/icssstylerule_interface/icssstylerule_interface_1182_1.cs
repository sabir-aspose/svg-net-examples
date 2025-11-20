using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (replace with your own file)
        var doc = new SVGDocument("sample.svg");

        // 2. Obtain the first style sheet (the <style> element creates a CSSStyleSheet)
        //    DocumentStyle gives access to the CSS view of the document.
        IDocumentStyle docStyle = doc.Style;
        ICSSStyleSheet styleSheet = (ICSSStyleSheet)docStyle.StyleSheets[0];

        // 3. Iterate over the rules in the sheet
        foreach (ICSSRule rule in styleSheet.CSSRules)
        {
            // 4. We are interested only in style‑rules (ignore @‑rules, unknown rules, etc.)
            if (rule is ICSSStyleRule styleRule)
            {
                Console.WriteLine($"Selector : {styleRule.SelectorText}");

                // The declaration block of the rule
                ICSSStyleDeclaration decl = styleRule.Style;

                // Show current declarations
                Console.WriteLine($"Original declarations : {decl.CSSText}");

                // 5. Change a property – here we set fill to red
                decl.CSSText = "fill: red;";

                Console.WriteLine($"Modified declarations : {decl.CSSText}");
                break; // demo stops after the first style rule
            }
        }

        // 6. Save the modified SVG (optional)
        doc.Save("sample_modified.svg");
    }
}
