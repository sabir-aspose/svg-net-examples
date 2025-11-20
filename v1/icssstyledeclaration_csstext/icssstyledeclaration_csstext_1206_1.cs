using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("input.svg");

        // Get the first CSS style rule (if any) from the document's style sheets
        var styleSheet = doc.StyleSheets[0] as ICSSStyleSheet;
        var styleRule   = styleSheet?.CssRules[0] as ICSSStyleRule;

        if (styleRule != null)
        {
            // 1️⃣ Read the current CSS text of the rule
            string originalCss = styleRule.Style.CSSText;
            Console.WriteLine("Original CSS: " + originalCss);

            // 2️⃣ Replace the whole declaration block
            styleRule.Style.CSSText = "fill:#00ff00;stroke:#0000ff;stroke-width:2";

            // Verify the change
            Console.WriteLine("Modified CSS: " + styleRule.Style.CSSText);
        }

        // Save the modified SVG
        doc.Save("output.svg");
    }
}
