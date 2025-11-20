using System;
using Aspose.Svg;                     // Core SVG types
using Aspose.Svg.Dom.Css;             // IStyleSheetList lives here

class Program
{
    static void Main()
    {
        // Load an SVG file (replace the path with your own file)
        var doc = new SvgDocument("sample.svg");

        // The document exposes its style‑sheet collection as IStyleSheetList.
        // (In Aspose.SVG the property is called StyleSheets.)
        IStyleSheetList styleSheets = doc.StyleSheets;

        // How many style‑sheets are attached to the document?
        int count = styleSheets.Length;
        Console.WriteLine($"The SVG contains {count} style‑sheet(s).");

        // Simple iteration – only possible when count > 0
        for (int i = 0; i < count; i++)
        {
            // Each item is an IStyleSheet; you can inspect its content, media, etc.
            var sheet = styleSheets.Item(i);
            Console.WriteLine($"Sheet #{i + 1}: {sheet.Href ?? "(inline)"}");
        }
    }
}
