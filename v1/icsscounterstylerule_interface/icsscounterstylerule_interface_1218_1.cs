using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains an @counter-style rule.
        //    (The SVG can be a file, a stream, or a string – here we use a file path.)
        var doc = new SVGDocument("counter-style.svg");

        // 2. Get the CSS style sheet attached to the document.
        IDocumentCSS cssDoc = doc as IDocumentCSS;
        ICSSStyleSheet styleSheet = cssDoc?.StyleSheets?.Item(0);   // first style sheet

        if (styleSheet == null)
        {
            Console.WriteLine("No CSS style sheet found.");
            return;
        }

        // 3. Walk through all CSS rules and look for @counter-style rules.
        for (uint i = 0; i < styleSheet.CssRules.Length; i++)
        {
            ICSSRule rule = styleSheet.CssRules.Item(i);

            // The rule implements ICSSCounterStyleRule when it is an @counter-style rule.
            if (rule is ICSSCounterStyleRule counterRule)
            {
                Console.WriteLine($"Counter style name : {counterRule.Name}");
                Console.WriteLine($"  Type    : {counterRule.CounterType}");
                Console.WriteLine($"  Fallback: {counterRule.Fallback}");
                Console.WriteLine($"  Glyphs  : {counterRule.Glyphs}");
                Console.WriteLine($"  Prefix  : {counterRule.Prefix}");
                Console.WriteLine($"  Suffix  : {counterRule.Suffix}");
            }
        }
    }
}
