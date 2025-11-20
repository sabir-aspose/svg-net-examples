using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class OwnerRuleDemo
{
    static void Main()
    {
        // 1. Load an SVG that contains an @import rule.
        //    (the file can be any SVG; the important part is that its <style>
        //     element contains something like: @import url("extra.css"); )
        var doc = new SVGDocument("sample-with-import.svg");

        // 2. The document implements IDocumentCSS – it exposes the collection of
        //    style sheets that belong to the document.
        //    (The property name is not shown in the extracted docs, but it is
        //    the standard way to reach the style sheets in Aspose.SVG.)
        var cssDoc = (IDocumentCSS)doc;
        var styleSheets = cssDoc.StyleSheets;   // ICSSStyleSheet[] or IList<ICSSStyleSheet>

        // 3. Iterate over the style sheets and inspect OwnerRule.
        foreach (ICSSStyleSheet sheet in styleSheets)
        {
            // If the sheet was brought in by @import, OwnerRule is not null.
            ICSSRule owner = sheet.OwnerRule;

            if (owner != null)
            {
                Console.WriteLine("Style sheet comes from an @import rule.");
                Console.WriteLine($"Owner rule type: {owner.GetType().Name}");
                // You could cast to a more specific type (e.g., ICSSImportRule)
                // if you need to read the imported URL, but the cast is not
                // required for this minimal demo.
            }
            else
            {
                Console.WriteLine("Style sheet is attached directly to the document (e.g., <style> or <link>).");
                // In this case you can use sheet.OwnerNode to get the element.
                Console.WriteLine($"Owner node: {sheet.OwnerNode?.NodeName ?? "null"}");
            }
        }
    }
}
