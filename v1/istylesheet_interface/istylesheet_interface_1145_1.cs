using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains one or more <style> or <link> elements.
        var doc = new SvgDocument("sample.svg");

        // The document exposes its style‑sheet collection as IStyleSheetList.
        IStyleSheetList sheets = doc.StyleSheets;

        Console.WriteLine($"Document has {sheets.Length} style sheet(s).");

        // Iterate through each style sheet and read its properties.
        for (int i = 0; i < sheets.Length; i++)
        {
            ICSSStyleSheet sheet = sheets[i];          // concrete CSS sheet
            Console.WriteLine($"--- Sheet #{i} ---");
            Console.WriteLine($"Href      : {sheet.Href ?? "(inline)"}");
            Console.WriteLine($"Type      : {sheet.Type}");
            Console.WriteLine($"Disabled  : {sheet.Disabled}");
            Console.WriteLine($"OwnerNode : {sheet.OwnerNode?.NodeName ?? "none"}");

            // Example: temporarily disable the first sheet
            if (i == 0)
            {
                sheet.Disabled = true;   // forces a style re‑resolution
                Console.WriteLine("First sheet disabled.");
            }
        }

        // Save the modified SVG (the disabled flag is persisted in the DOM).
        doc.Save("sample_modified.svg");
    }
}
