using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // SVG that contains a @counter-style rule
        // <style>
        //   @counter-style my‑dots {
        //       system: cyclic;
        //       symbols: "•";
        //       prefix: "(";
        //       suffix: ")";
        //   }
        // </style>
        const string svgPath = "counter-style.svg";

        // Load the SVG document
        using (var doc = new SVGDocument(svgPath))
        {
            // Obtain the CSS view of the document
            var cssDoc = (IDocumentCSS)doc;

            // Assume the first style sheet (<style> element) holds the rule
            var styleSheet = cssDoc.StyleSheets[0];

            // Walk through all CSS rules in that sheet
            foreach (ICSSRule rule in styleSheet.CssRules)
            {
                // We are interested only in @counter‑style rules
                if (rule is ICSSCounterStyleRule counterRule)
                {
                    // CounterType is the type of the counter (e.g., "cyclic")
                    Console.WriteLine($"Counter name : {counterRule.Name}");
                    Console.WriteLine($"Counter type : {counterRule.CounterType}");
                    Console.WriteLine($"Prefix       : {counterRule.Prefix}");
                    Console.WriteLine($"Suffix       : {counterRule.Suffix}");
                }
            }
        }
    }
}
