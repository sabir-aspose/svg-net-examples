using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Build an <a> element that points to https://example.com
        //    and set its target to "_blank" (open in a new window/tab).
        var aBuilder = new SVGAElementBuilder()
                           .SetHref("https://example.com")
                           .SetTarget("_blank");   // <-- sets the target attribute

        SVGAElement link = aBuilder.Build();

        // 3. Add a simple text node as the link’s child.
        var text = doc.CreateElementNS(SVGNamespace.SVG, "text");
        text.SetAttribute("x", "10");
        text.SetAttribute("y", "30");
        text.TextContent = "Visit Example";
        link.AppendChild(text);

        // 4. Append the link to the root <svg> element.
        doc.RootElement.AppendChild(link);

        // 5. Read back the target value via the Target property.
        SVGAnimatedString targetAnim = link.Target;
        Console.WriteLine($"Link target = \"{targetAnim.BaseVal}\"");   // prints: _blank

        // 6. Save the SVG (optional).
        doc.Save("link.svg");
    }
}
