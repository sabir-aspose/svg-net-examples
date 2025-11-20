using System;
using Aspose.Svg;                     // Core SVG API
using Aspose.Svg.Dom.Css;             // IStyleSheet, IStyleSheetList, ICSSStyleSheet

class Program
{
    static void Main()
    {
        // Load an SVG file that contains one or more <style> elements or linked CSS files.
        var svgDoc = new SvgDocument("sample.svg");

        // The document exposes its style‑sheet collection as IStyleSheetList.
        IStyleSheetList styleSheets = svgDoc.StyleSheets;

        Console.WriteLine($"Document contains {styleSheets.Length} style sheet(s).");

        // Iterate through the list and print the content‑type of each sheet.
        for (int i = 0; i < styleSheets.Length; i++)
        {
            // Each entry implements IStyleSheet (or a derived interface such as ICSSStyleSheet).
            IStyleSheet sheet = styleSheets.Item(i);

            // The Type property tells us the MIME type, e.g. "text/css".
            Console.WriteLine($"StyleSheet #{i}: Type = \"{sheet.Type}\"");
        }
    }
}
