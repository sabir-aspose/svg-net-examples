using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG document that contains an internal <style> element.
        // (Any SVG with CSS works – the example assumes the file exists.)
        var doc = new SVGDocument("sample.svg");

        // Obtain the CSS style sheet attached to the document.
        // The IDocumentCSS interface (exposed by SVGDocument) gives access to the style sheet.
        var cssDoc = (IDocumentCSS)doc;
        ICSSStyleSheet styleSheet = cssDoc.StyleSheets[0];   // first style sheet

        // The style sheet holds an ICSSRuleList (its CssRules collection).
        ICSSRuleList ruleList = styleSheet.CssRules;

        // 1️⃣ How many CSS rules are present?
        Console.WriteLine($"Number of CSS rules: {ruleList.Length}");

        // 2️⃣ Iterate through the rules using the Length property and Item indexer.
        for (int i = 0; i < ruleList.Length; i++)
        {
            ICSSRule rule = ruleList.Item(i);
            // For demonstration we just print the rule’s textual representation.
            Console.WriteLine($"Rule {i}: {rule.CssText}");
        }
    }
}
