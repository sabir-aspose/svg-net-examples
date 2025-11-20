using System;
using Aspose.Svg;                 // core namespace
using Aspose.Svg.Dom;            // Document class
using Aspose.Svg.Dom.Css;        // IStyleSheetList, IStyleSheet, ICSSStyleSheet

class Program
{
    static void Main()
    {
        // Load an SVG (or HTML) file that contains <link> or <style> elements.
        // The Document constructor that accepts a file path is part of Aspose.SVG.
        Document doc = new Document("sample.svg");

        // Get the collection of style sheets attached to the document.
        IStyleSheetList sheets = doc.StyleSheets;

        Console.WriteLine($"Found {sheets.Length} style sheet(s).");

        // Iterate through the list (the list implements IEnumerable<ICSSStyleSheet>).
        foreach (ICSSStyleSheet sheet in sheets)
        {
            // The sheet implements IStyleSheet, so we can read common properties.
            IStyleSheet baseSheet = sheet as IStyleSheet;

            // Print basic information.
            Console.WriteLine($"--- StyleSheet #{sheet.Index} ---");
            Console.WriteLine($"Disabled : {baseSheet.Disabled}");
            Console.WriteLine($"Href     : {baseSheet.Href ?? "(inline)"}");

            // The node that introduced the sheet (LINK or STYLE element).
            Console.WriteLine($"Owner node name : {baseSheet.OwnerNode?.NodeName ?? "N/A"}");
        }
    }
}
