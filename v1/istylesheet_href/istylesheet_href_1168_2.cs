using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG document that may contain linked or inline style sheets
        var doc = new SVGDocument("sample.svg");

        // The document exposes its style‑sheet collection (IStyleSheetList)
        IStyleSheetList styleSheets = doc.StyleSheets;

        // Iterate through the collection
        for (int i = 0; i < styleSheets.Length; i++)
        {
            // Each entry implements IStyleSheet
            IStyleSheet sheet = styleSheets[i];

            // Href is the URL of a linked sheet; null for an inline sheet
            string location = sheet.Href ?? "(inline style sheet)";
            Console.WriteLine($"Style sheet #{i}: {location}");
        }
    }
}
