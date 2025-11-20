using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;          // ICSSRuleList, ICSSRule, ICSSStyleSheet

class Program
{
    static void Main()
    {
        // Load an SVG that contains an internal <style> element
        using (var document = new SVGDocument("sample.svg"))
        {
            // Get the CSS view of the document
            IDocumentCSS cssDoc = document as IDocumentCSS;
            if (cssDoc == null) return;

            // The document may have several style sheets; take the first one
            ICSSStyleSheet styleSheet = cssDoc.StyleSheets[0] as ICSSStyleSheet;
            if (styleSheet == null) return;

            // The top‑level list of rules in the style sheet
            ICSSRuleList ruleList = styleSheet.CssRules;

            Console.WriteLine($"Total rules: {ruleList.Length}");

            // Iterate with foreach (ICSSRuleList implements IEnumerable<ICSSRule>)
            foreach (ICSSRule rule in ruleList)
            {
                Console.WriteLine($"- Rule [{rule.GetType().Name}]: {rule.CSSText}");
            }

            // Access a rule by index using the Item property
            ICSSRule firstRule = ruleList.Item(0);
            if (firstRule != null)
            {
                // Example: change the text of the first rule
                firstRule.CSSText = "rect { fill: red; }";
            }

            // Save the modified SVG
            document.Save("sample_modified.svg");
        }
    }
}
