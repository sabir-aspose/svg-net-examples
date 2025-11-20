using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class OwnerNodeDemo
{
    static void Main()
    {
        // 1. Load an SVG that contains an inline <style> element.
        //    (The file can be any SVG; here we assume "sample.svg" exists.)
        var document = new SVGDocument("sample.svg");

        // 2. Get the collection of style sheets attached to the document.
        //    The SVGDocument implements IStyleSheetList via the StyleSheets property.
        IStyleSheetList styleSheets = document.StyleSheets;

        // 3. Iterate through each style sheet and print information about its owner node.
        foreach (ICSSStyleSheet sheet in styleSheets)
        {
            // OwnerNode is null for @import‑ed sheets; otherwise it points to the <style> element.
            Node owner = sheet.OwnerNode;

            if (owner != null)
            {
                // The node name will be "style" for an inline style block.
                Console.WriteLine($"Style sheet comes from a <{owner.NodeName}> element.");
                // Example: you could read an attribute from the owner node:
                string typeAttr = owner.GetAttribute("type");
                Console.WriteLine($"  type attribute = \"{typeAttr}\"");
            }
            else
            {
                Console.WriteLine("Style sheet is imported (OwnerNode is null).");
            }
        }
    }
}
