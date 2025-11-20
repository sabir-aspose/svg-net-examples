using System;
using System.Linq;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG document that contains at least one <style> element.
        // (Replace "sample.svg" with the path to your file.)
        var doc = new SVGDocument("sample.svg");

        // Find the first <style> element in the document.
        var styleElement = doc.RootElement
                              .Descendants()
                              .OfType<SVGStyleElement>()
                              .FirstOrDefault();

        if (styleElement == null)
        {
            Console.WriteLine("No <style> element found.");
            return;
        }

        // Get the style sheet associated with that <style> element.
        IStyleSheet sheet = styleElement.Sheet;

        // Check whether the sheet has a parent (i.e. was imported).
        IStyleSheet parent = sheet.ParentStyleSheet;

        if (parent == null)
        {
            Console.WriteLine("The style sheet is a top‑level sheet (no parent).");
        }
        else
        {
            Console.WriteLine("The style sheet was imported.");
            // You can now inspect the parent sheet, e.g. its href or owner node.
            Console.WriteLine($"Parent href: {parent.Href}");
        }
    }
}
