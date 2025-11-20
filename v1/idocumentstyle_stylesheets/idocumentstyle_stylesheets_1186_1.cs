using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG (or HTML) document.
        //    The concrete type implements the generic Document interface.
        Document document = new Document("sample.svg");

        // 2. Cast the document to IDocumentStyle to get style‑sheet access.
        IDocumentStyle docStyle = (IDocumentStyle)document;

        // 3. Obtain the list of style sheets.
        IStyleSheetList styleSheets = docStyle.StyleSheets;

        // 4. Show how many style sheets were found.
        Console.WriteLine($"Found {styleSheets.Length} style sheet(s).");

        // 5. Iterate through the collection.
        for (int i = 0; i < styleSheets.Length; i++)
        {
            // Each entry is an ICSSStyleSheet.
            ICSSStyleSheet sheet = styleSheets.Item(i);

            // Example: print the href (for linked sheets) and whether it is disabled.
            Console.WriteLine($"Sheet #{i}:");
            Console.WriteLine($"  Href    = {sheet.Href}");
            Console.WriteLine($"  Disabled= {sheet.Disabled}");
        }
    }
}
