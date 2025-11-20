using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains an internal <style> element
        var doc = new SVGDocument("example.svg");

        // The document implements IDocumentCSS – we can obtain its style sheets
        var cssDoc = (IDocumentCSS)doc;
        var styleSheets = cssDoc.StyleSheets;               // ICSSStyleSheetList

        // Assume there is at least one style sheet
        var sheet = styleSheets[0];                         // ICSSStyleSheet
        var ruleList = sheet.CSSRules;                      // ICSSRuleList

        Console.WriteLine($"Total rules: {ruleList.Length}");

        // Iterate through the rules using the Item indexer
        for (int i = 0; i < ruleList.Length; i++)
        {
            ICSSRule rule = ruleList[i];                    // <-- Item indexer
            if (rule == null) continue;

            // Show the type of rule (style rule, media rule, etc.)
            Console.WriteLine($"Rule #{i}: {rule.GetType().Name}");

            // If it is a style rule we can inspect its selector and declarations
            if (rule is ICSSStyleRule styleRule)
            {
                Console.WriteLine($"  Selector: {styleRule.SelectorText}");
                Console.WriteLine($"  Declarations: {styleRule.Style.CssText}");
            }
        }
    }
}
