using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <style> element with an @import rule.
        using (var document = new SVGDocument("sample-with-import.svg"))
        {
            // The document implements IDocumentCSS – we can get the style sheets.
            var cssDocument = (IDocumentCSS)document;
            var styleSheets = cssDocument.StyleSheets;   // collection of ICSSStyleSheet

            foreach (ICSSStyleSheet sheet in styleSheets)
            {
                // Walk through all CSS rules in the sheet.
                foreach (ICSSRule rule in sheet.CSSRules)
                {
                    // Look for an @import rule.
                    if (rule is ICSSImportRule importRule)
                    {
                        Console.WriteLine($"Import href: {importRule.Href}");

                        // Try to obtain the imported style sheet.
                        ICSSStyleSheet imported = importRule.StyleSheet;
                        if (imported != null)
                        {
                            Console.WriteLine("  Imported sheet is loaded. Its rules:");
                            foreach (ICSSRule innerRule in imported.CSSRules)
                            {
                                // For demonstration we just print the rule type.
                                Console.WriteLine($"    - {innerRule.GetType().Name}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("  Imported sheet not loaded (null).");
                        }
                    }
                }
            }
        }
    }
}
