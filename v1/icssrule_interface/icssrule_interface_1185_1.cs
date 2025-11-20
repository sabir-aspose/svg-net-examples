using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains an internal <style> element
        var doc = new SVGDocument("sample.svg");

        // Get the first style sheet (there may be several)
        var styleSheet = (ICSSStyleSheet)doc.StyleSheets[0];

        // Iterate over all CSS rules in the sheet
        foreach (ICSSRule rule in styleSheet.CSSRules)
        {
            Console.WriteLine("Original rule: " + rule.CSSText);

            // Simple example: prepend a comment to every rule
            rule.CSSText = "/* modified */ " + rule.CSSText;
        }

        // Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
