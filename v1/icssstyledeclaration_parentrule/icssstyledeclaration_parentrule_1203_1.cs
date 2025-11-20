using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains an internal <style> block.
        using (SvgDocument doc = new SvgDocument("example.svg"))
        {
            // The document may contain one or more CSS style sheets.
            var styleSheets = doc.CssStyleSheets;
            if (styleSheets.Count == 0)
            {
                Console.WriteLine("No CSS style sheets found.");
                return;
            }

            // Take the first style sheet (for simplicity).
            ICSSStyleSheet sheet = styleSheets[0];

            // Iterate over all rules in the sheet.
            foreach (ICSSRule rule in sheet.CssRules)
            {
                // We are interested only in style rules (rule sets).
                // A style rule implements ICSSStyleRule.
                if (rule is ICSSStyleRule styleRule)
                {
                    // The declaration block of the rule.
                    ICSSStyleDeclaration decl = styleRule.Style;

                    // ParentRule points back to the rule that contains this declaration.
                    ICSSRule parent = decl.ParentRule;

                    // parent is the same object as styleRule, but we show the round‑trip.
                    Console.WriteLine($"Selector: {styleRule.SelectorText}");
                    Console.WriteLine($"Parent rule type: {parent.Type}");   // short value defined by ICSSRule.Type
                    Console.WriteLine();
                }
            }
        }
    }
}
