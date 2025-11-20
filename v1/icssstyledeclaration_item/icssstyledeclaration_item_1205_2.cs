using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG document that contains an internal <style> element.
        // (Replace the path with a real file on your machine.)
        var doc = new SVGDocument("sample.svg");

        // Get the CSS style sheet attached to the document.
        // IDocumentCSS is implemented by SVGDocument.
        var cssDoc = (IDocumentCSS)doc;
        ICSSStyleSheet styleSheet = cssDoc.StyleSheets[0];   // first style sheet

        // Get the list of CSS rules (e.g., style rules, @keyframes, …)
        ICSSRuleList ruleList = styleSheet.CssRules;

        // Find the first style rule (for demonstration)
        ICSSStyleRule styleRule = null;
        foreach (var rule in ruleList)
        {
            if (rule is ICSSStyleRule sr)
            {
                styleRule = sr;
                break;
            }
        }

        if (styleRule == null)
        {
            Console.WriteLine("No style rule found.");
            return;
        }

        // The declaration block of the rule – this is where Item lives.
        ICSSStyleDeclaration decl = styleRule.Style;

        // Iterate over all explicitly‑set properties using the indexer.
        for (int i = 0; i < decl.Length; i++)
        {
            // The property name can be obtained via the IEnumerable<string> implementation.
            // Here we simply output the raw CSS text for each property.
            string value = decl[i];               // <-- Item indexer
            Console.WriteLine($"Property #{i}: {value}");
        }
    }
}
