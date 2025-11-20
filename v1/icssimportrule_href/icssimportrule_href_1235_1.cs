using System;
using Aspose.Svg;                 // Core SVG classes
using Aspose.Svg.Dom.Css;         // CSS‑related interfaces

class Program
{
    static void Main()
    {
        // 1. Load an SVG file that contains a @import rule.
        //    (Replace "sample.svg" with the path to your file.)
        SvgDocument svg = new SvgDocument("sample.svg");

        // 2. Obtain a CSS style sheet from the document.
        //    The exact property name may differ – the important part is that
        //    you end up with an object that implements ICSSStyleSheet.
        var styleSheet = svg.StyleSheets[0];   // placeholder for illustration

        // 3. Walk through the rules of the style sheet.
        foreach (var rule in styleSheet.Rules)   // placeholder for illustration
        {
            // 4. Find @import rules.
            if (rule is ICSSImportRule importRule)
            {
                // 5. Read the Href – this is the URI of the imported style sheet.
                string importedUri = importRule.Href;

                Console.WriteLine($"@import rule points to: {importedUri}");
            }
        }
    }
}
