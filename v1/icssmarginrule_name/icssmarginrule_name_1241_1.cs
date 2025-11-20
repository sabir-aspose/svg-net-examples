using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a @margin rule
        var svgDoc = new SVGDocument("sample.svg");

        // Get the CSS style sheet associated with the document
        IDocumentCSS docCss = svgDoc as IDocumentCSS;
        ICSSStyleSheet styleSheet = docCss?.StyleSheets[0];

        if (styleSheet == null) return;

        // Walk through all rules in the sheet
        foreach (ICSSRule rule in styleSheet.CssRules)
        {
            // Look for a margin at‑rule
            if (rule is ICSSMarginRule marginRule)
            {
                // The Name property gives the at‑rule name (without '@')
                Console.WriteLine($"Found @margin rule – Name: {marginRule.Name}");

                // You can also inspect its declaration block
                Console.WriteLine($"Style declarations: {marginRule.Style.CssText}");
            }
        }
    }
}
