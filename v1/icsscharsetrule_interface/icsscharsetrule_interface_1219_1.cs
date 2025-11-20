using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains an external CSS file or an internal <style> element
        var document = new SVGDocument("sample.svg");

        // Get the CSS style sheet attached to the document (if any)
        IDocumentStyle docStyle = document as IDocumentStyle;
        ICSSStyleSheet cssSheet = docStyle?.StyleSheets?.Item(0) as ICSSStyleSheet;
        if (cssSheet == null) return;

        // Search the rule list for a @charset rule
        foreach (ICSSRule rule in cssSheet.CSSRules)
        {
            if (rule is ICSSCharsetRule charsetRule)
            {
                // Read the declared encoding
                Console.WriteLine($"Original @charset: {charsetRule.Encoding}");

                // Change it (e.g., to UTF‑8) before saving
                charsetRule.Encoding = "UTF-8";
                Console.WriteLine($"Modified @charset: {charsetRule.Encoding}");
                break;
            }
        }

        // Save the SVG – the new @charset value will be written out
        document.Save("sample_modified.svg");
    }
}
