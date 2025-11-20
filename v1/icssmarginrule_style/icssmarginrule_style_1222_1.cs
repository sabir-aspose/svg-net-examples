using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains an @margin rule.
        //    (The SVG can be any file – here we create a tiny one in‑memory.)
        var svgContent = @"
            <svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>
                <style type='text/css'>
                    @margin {
                        margin-top: 10px;
                        margin-bottom: 20px;
                    }
                </style>
                <rect width='100' height='100' fill='lightblue'/>
            </svg>";
        using var document = new SVGDocument(svgContent);

        // 2. Get the CSS style sheet attached to the document.
        IDocumentCSS docCss = document as IDocumentCSS;
        ICSSStyleSheet styleSheet = docCss?.StyleSheets[0];   // first (and only) sheet

        // 3. Find the @margin rule inside the sheet.
        ICSSMarginRule marginRule = null;
        foreach (ICSSRule rule in styleSheet.CssRules)
        {
            if (rule is ICSSMarginRule mr)
            {
                marginRule = mr;
                break;
            }
        }

        if (marginRule == null)
        {
            Console.WriteLine("@margin rule not found.");
            return;
        }

        // 4. Read the existing declaration block.
        ICSSStyleDeclaration decl = marginRule.Style;
        Console.WriteLine("Original @margin CSS:");
        Console.WriteLine(decl.CSSText);   // → "margin-top: 10px; margin-bottom: 20px;"

        // 5. Modify a property (or add a new one).
        decl.SetProperty("margin-left", "15px");   // add left margin
        decl.RemoveProperty("margin-bottom");     // remove bottom margin

        // 6. Write the updated CSS back (the declaration block updates automatically).
        Console.WriteLine("\nUpdated @margin CSS:");
        Console.WriteLine(decl.CSSText);   // → "margin-top: 10px; margin-left: 15px;"

        // (Optional) Save the modified SVG to verify the change.
        document.Save("modified.svg");
    }
}
