using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG file (any valid SVG that contains <style> or linked CSS)
        var doc = new SVGDocument("sample.svg");

        // The document exposes its style‑sheet collection as IStyleSheetList
        IStyleSheetList styleSheets = doc.StyleSheets;

        Console.WriteLine($"Number of style sheets: {styleSheets.Length}");

        // Access by index
        for (int i = 0; i < styleSheets.Length; i++)
        {
            ICSSStyleSheet sheet = styleSheets.Item(i);
            Console.WriteLine($"Sheet {i} – rules count: {sheet.CSSRules.Count}");
        }

        // Or simply enumerate
        foreach (ICSSStyleSheet sheet in styleSheets)
        {
            // Example: print the first rule text (if any)
            if (sheet.CSSRules.Count > 0)
                Console.WriteLine($"First rule: {sheet.CSSRules[0].CssText}");
        }
    }
}
