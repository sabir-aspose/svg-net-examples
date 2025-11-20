using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <style> block with an @page rule.
        var doc = new SVGDocument("input.svg");

        // 2. Get the CSS style sheet attached to the document.
        IDocumentCSS cssDoc = (IDocumentCSS)doc;
        ICSSStyleSheet styleSheet = cssDoc.StyleSheets[0];   // first style sheet

        // 3. Find the first @page rule in the sheet.
        ICSSPageRule pageRule = null;
        foreach (ICSSRule rule in styleSheet.CssRules)
        {
            if (rule is ICSSPageRule p)
            {
                pageRule = p;
                break;
            }
        }

        if (pageRule == null)
        {
            Console.WriteLine("No @page rule found.");
            return;
        }

        // 4. Access the declaration‑block via the Style property.
        ICSSStyleDeclaration decl = pageRule.Style;

        // 5. Read the current declarations.
        Console.WriteLine("Original @page declarations: " + decl.CSSText);

        // 6. Replace the declarations (e.g., set page margins).
        decl.CSSText = "size: A4; margin: 2cm;";

        // 7. Save the modified SVG.
        doc.Save("output.svg");
        Console.WriteLine("Modified SVG saved.");
    }
}
