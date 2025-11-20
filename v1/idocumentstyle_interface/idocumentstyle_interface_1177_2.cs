using System;
using Aspose.Svg;                     // Core document classes
using Aspose.Svg.Dom.Css;            // CSS‑related interfaces

class Program
{
    static void Main()
    {
        // 1. Load an SVG (or HTML) document.
        //    The concrete type implements the generic Document interface.
        var document = new SvgDocument("sample.svg");

        // 2. Cast the document to IDocumentStyle to get CSS access.
        var docStyle = document as IDocumentStyle;
        if (docStyle == null)
        {
            Console.WriteLine("Document does not expose style information.");
            return;
        }

        // 3. Enumerate all style sheets found in the document.
        Console.WriteLine($"Found {docStyle.StyleSheets.Count} style sheet(s).");
        foreach (var sheet in docStyle.StyleSheets)
        {
            // 4. Show how many CSS rules each sheet contains.
            Console.WriteLine($"- Sheet with {sheet.CSSRules.Count} rule(s).");
        }
    }
}
