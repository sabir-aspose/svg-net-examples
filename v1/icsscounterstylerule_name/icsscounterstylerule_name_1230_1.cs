using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a @counter-style rule
        using (var document = new SVGDocument("counter-style.svg"))
        {
            // Get the CSS view of the document
            IDocumentCSS cssDoc = document as IDocumentCSS;
            ICSSStyleSheet styleSheet = cssDoc?.StyleSheets?.Item(0);

            if (styleSheet == null) return;

            // Walk through all CSS rules
            for (uint i = 0; i < styleSheet.CssRules.Length; i++)
            {
                ICSSRule rule = styleSheet.CssRules.Item(i);
                // We are interested only in @counter-style rules
                if (rule is ICSSCounterStyleRule counterRule)
                {
                    Console.WriteLine($"Counter‑style name: {counterRule.Name}");
                    // Additional info (optional)
                    Console.WriteLine($"  Type: {counterRule.CounterType}");
                    Console.WriteLine($"  Fallback: {counterRule.Fallback}");
                }
            }
        }
    }
}
