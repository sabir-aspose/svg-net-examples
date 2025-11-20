using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG document (Document implements IDocumentCSS)
        Document doc = new Document("sample.svg");

        // Cast to the CSS‑aware interface
        IDocumentCSS cssDoc = doc as IDocumentCSS;
        if (cssDoc == null) return;

        // List all style sheets present in the SVG
        foreach (ICSSStyleSheet sheet in cssDoc.StyleSheets)
            Console.WriteLine($"Style sheet: {sheet.Href ?? "[inline]"}");

        // Find an element we want to inspect (e.g., <rect id="myRect"/>)
        Element target = doc.GetElementById("myRect");
        if (target != null)
        {
            // Get the computed override style for the element (no pseudo‑element)
            ICSSStyleDeclaration decl = cssDoc.GetOverrideStyle(target, string.Empty);
            Console.WriteLine("Override style for #myRect:");
            foreach (var name in decl.GetPropertyNames())
                Console.WriteLine($"{name}: {decl.GetPropertyValue(name)}");
        }
    }
}
