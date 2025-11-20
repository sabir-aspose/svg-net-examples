using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a @counter-style rule.
        // Example SVG (counter.svg):
        // <svg xmlns="http://www.w3.org/2000/svg">
        //   <style>
        //     @counter-style my-counter {
        //         prefix: "§ ";
        //         suffix: " §";
        //         system: numeric;
        //     }
        //   </style>
        // </svg>
        using (var doc = new SVGDocument("counter.svg"))
        {
            // The document implements IDocumentCSS – it gives access to the CSS view.
            var cssDoc = doc as IDocumentCSS;
            if (cssDoc == null) return;

            // Assume the first style sheet contains the @counter-style rule.
            var styleSheet = cssDoc.StyleSheets[0];   // ICSSStyleSheet
            var rules = styleSheet.CssRules;         // ICSSRuleList

            foreach (var rule in rules)
            {
                // Look for a counter‑style rule.
                if (rule is ICSSCounterStyleRule counterRule)
                {
                    Console.WriteLine($"Counter name : {counterRule.Name}");
                    Console.WriteLine($"Prefix       : \"{counterRule.Prefix}\"");
                    Console.WriteLine($"Suffix       : \"{counterRule.Suffix}\"");
                }
            }
        }
    }
}
