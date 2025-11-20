using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains at least one <style> element or a linked CSS file.
        var doc = new SVGDocument("input.svg");

        // The document exposes its style‑sheet collection (IStyleSheetList).
        IStyleSheetList styleSheets = doc.StyleSheets;

        // If there is at least one style sheet, toggle its Disabled flag.
        if (styleSheets.Length > 0)
        {
            // Retrieve the first style sheet (the list returns IStyleSheet objects).
            IStyleSheet sheet = styleSheets.Item(0);

            Console.WriteLine($"Before change – Disabled = {sheet.Disabled}");

            // Disable the style sheet so its rules are ignored.
            sheet.Disabled = true;

            Console.WriteLine($"After change – Disabled = {sheet.Disabled}");
        }

        // Save the modified SVG (the disabled sheet will no longer affect rendering).
        doc.Save("output.svg");
    }
}
