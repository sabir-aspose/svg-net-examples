using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a @counter-style rule.
        //    (The SVG can be loaded from a file, stream or string.)
        var svgDocument = new SVGDocument("counter-style.svg");

        // 2. Get the CSS style sheet associated with the document.
        IDocumentCSS docCss = svgDocument as IDocumentCSS;
        ICSSStyleSheet styleSheet = docCss?.StyleSheets?.Item(0);   // first style sheet

        if (styleSheet == null)
        {
            Console.WriteLine("No CSS style sheet found.");
            return;
        }

        // 3. Walk through the CSS rule list and find an @counter-style rule.
        ICSSRuleList ruleList = styleSheet.CssRules;
        for (uint i = 0; i < ruleList.Length; i++)
        {
            ICSSRule rule = ruleList.Item(i);
            // The rule type for @counter-style is ICSSCounterStyleRule.
            if (rule is ICSSCounterStyleRule counterStyleRule)
            {
                // 4. Read the fallback value.
                string fallback = counterStyleRule.Fallback;

                Console.WriteLine($"Counter‑style name : {counterStyleRule.Name}");
                Console.WriteLine($"Fallback style    : {fallback}");
                Console.WriteLine($"Counter type      : {counterStyleRule.CounterType}");
                Console.WriteLine($"Glyphs            : {counterStyleRule.Glyphs}");
                Console.WriteLine($"Prefix            : {counterStyleRule.Prefix}");
                Console.WriteLine($"Suffix            : {counterStyleRule.Suffix}");
            }
        }
    }
}
