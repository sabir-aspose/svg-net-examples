using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG file that contains one or more <style> elements.
        using (SvgDocument doc = new SvgDocument("sample.svg"))
        {
            // The document exposes its style‑sheet collection via the Stylesheets property.
            // (The property type is IStyleSheetList.)
            IStyleSheetList styleSheets = doc.Stylesheets;

            // Show how many style sheets are attached to the document.
            Console.WriteLine($"Number of style sheets: {styleSheets.Length}");

            // Retrieve a specific style sheet by index using the Item indexer.
            // Here we get the first style sheet (index 0) if it exists.
            if (styleSheets.Length > 0)
            {
                ICSSStyleSheet firstSheet = styleSheets[0];   // <-- Item indexer

                // Example: print the raw CSS text of the retrieved sheet.
                Console.WriteLine("First style sheet CSS:");
                Console.WriteLine(firstSheet.CssText);
            }

            // Optional: iterate over all style sheets (demonstrates that the list is IEnumerable).
            foreach (ICSSStyleSheet sheet in styleSheets)
            {
                Console.WriteLine("---");
                Console.WriteLine(sheet.CssText);
            }
        }
    }
}
