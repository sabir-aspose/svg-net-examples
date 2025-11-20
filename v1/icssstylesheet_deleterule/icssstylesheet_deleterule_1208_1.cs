using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains an internal <style> element.
        var doc = new SVGDocument("input.svg");

        // 2. Obtain the first CSS style sheet attached to the document.
        //    The document implements IDocumentCSS, which exposes the
        //    collection of style sheets.  Here we take the first one.
        ICSSStyleSheet styleSheet = doc.CssStyleSheets[0];

        // 3. Show how many rules are present before deletion.
        Console.WriteLine($"Rules before delete: {styleSheet.CSSRules.Length}");

        // 4. Delete the rule at index 0 (the first rule).
        //    If the index is out of range the method throws an exception,
        //    so in production code you would check the bounds first.
        styleSheet.DeleteRule(0);

        // 5. Verify that the rule count has decreased.
        Console.WriteLine($"Rules after delete: {styleSheet.CSSRules.Length}");

        // 6. Save the modified SVG (the style sheet is now updated).
        doc.Save("output.svg");
    }
}
