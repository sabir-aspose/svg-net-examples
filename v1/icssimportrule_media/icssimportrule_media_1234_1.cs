using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains an @import rule
        var doc = new SVGDocument("sample.svg");

        // Get the style sheet attached to the document (if any)
        var styleSheet = doc.StyleSheets[0];   // first <style> element

        // Walk through all CSS rules in the sheet
        foreach (ICSSRule rule in styleSheet.CssRules)
        {
            // We are interested only in @import rules
            if (rule is ICSSImportRule importRule)
            {
                // Media list for this @import rule
                IMediaList media = importRule.Media;

                // Textual representation, e.g. "screen, print"
                string mediaText = media.MediaText;

                Console.WriteLine($"@import href=\"{importRule.Href}\" media=\"{mediaText}\"");
            }
        }
    }
}
