using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains an inline <style> element
        var svgPath = "sample.svg";
        using var document = new SVGDocument(svgPath);

        // 2. Access the collection of style sheets attached to the document
        //    (IDocumentStyle provides the StyleSheets property)
        IStyleSheetList styleSheets = document.StyleSheets;

        // 3. Take the first style sheet and cast it to ICSSStyleSheet
        ICSSStyleSheet cssSheet = styleSheets[0] as ICSSStyleSheet;
        if (cssSheet == null)
        {
            Console.WriteLine("No CSS style sheet found.");
            return;
        }

        // 4. Enumerate all CSS rules in the sheet
        foreach (ICSSRule rule in cssSheet.CSSRules)
        {
            // We are interested only in ordinary style rules (selector + declarations)
            if (rule is ICSSStyleRule styleRule)
            {
                Console.WriteLine($"Selector : {styleRule.SelectorText}");
                Console.WriteLine($"Declarations: {styleRule.Style.CSSText}");
                Console.WriteLine(new string('-', 40));
            }
        }

        // 5. (Optional) Show whether the sheet was imported
        if (cssSheet.OwnerRule != null)
            Console.WriteLine("This sheet was loaded via an @import rule.");
    }
}
