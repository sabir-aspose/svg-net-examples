using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains an embedded <style> element
        var doc = new SVGDocument("sample.svg");

        // The document implements IDocumentCSS – gives access to style sheets
        var cssDoc = (IDocumentCSS)doc;

        // Iterate over all style sheets attached to the document
        foreach (ICSSStyleSheet sheet in cssDoc.StyleSheets)
        {
            Console.WriteLine($"Style sheet: {sheet.Name}");

            // CSSRules gives the complete list of rules in this sheet
            ICSSRuleList rules = sheet.CSSRules;

            for (int i = 0; i < rules.Length; i++)
            {
                ICSSRule rule = rules[i];

                // Show the raw text of the rule
                Console.WriteLine($"  Rule {i}: {rule.CSSText}");

                // If it is a normal style rule, we can read selector & declarations
                if (rule is ICSSStyleRule styleRule)
                {
                    Console.WriteLine($"    Selector : {styleRule.SelectorText}");
                    Console.WriteLine($"    Declarations : {styleRule.Style.CSSText}");
                }
                // Unknown/unsupported rules are represented by ICSSUnknownRule
                else if (rule is ICSSUnknownRule unknown)
                {
                    Console.WriteLine($"    (unknown rule – preserved as is)");
                }
            }
        }
    }
}
