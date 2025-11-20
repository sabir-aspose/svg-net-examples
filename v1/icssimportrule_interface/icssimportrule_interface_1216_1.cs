using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // -------------------------------------------------------------
        // 1. Load an SVG that contains a @import rule in its <style> tag.
        // -------------------------------------------------------------
        using (var svgDoc = new SVGDocument("sample.svg"))
        {
            // The document implements IDocumentCSS – gives access to CSS view.
            var cssDoc = svgDoc as IDocumentCSS;
            if (cssDoc == null) return;   // safety check

            // ---------------------------------------------------------
            // 2. Walk through every style sheet attached to the document.
            // ---------------------------------------------------------
            foreach (var styleSheet in cssDoc.StyleSheets)
            {
                // -------------------------------------------------
                // 3. Examine each rule in the sheet.
                // -------------------------------------------------
                foreach (ICSSRule rule in styleSheet.CssRules)
                {
                    // Try to treat the rule as an @import rule.
                    var importRule = rule as ICSSImportRule;
                    if (importRule == null) continue;   // not an import rule

                    // -------------------------------------------------
                    // 4. Use the three members defined by ICSSImportRule.
                    // -------------------------------------------------
                    Console.WriteLine($"Imported stylesheet URL : {importRule.Href}");

                    // Media list – may be empty (means “all”).
                    Console.WriteLine($"Media count : {importRule.Media.Length}");
                    for (int i = 0; i < importRule.Media.Length; i++)
                        Console.WriteLine($"  media[{i}] = {importRule.Media.Item}");

                    // The actual imported sheet – null if not yet loaded.
                    var importedSheet = importRule.StyleSheet;
                    Console.WriteLine(importedSheet != null
                        ? "Imported sheet is already loaded."
                        : "Imported sheet not loaded (or unsupported media).");
                }
            }
        }
    }
}
