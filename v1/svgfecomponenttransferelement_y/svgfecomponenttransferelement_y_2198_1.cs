using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG (or create a new one)
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // 2. Create a <filter> element that will hold the primitives
        var filter = (SVGFilterElement)doc.CreateElementNS(SVGNamespace.SVG, "filter");
        filter.SetAttribute("id", "myFilter");
        root.AppendChild(filter);

        // 3. Create the <feComponentTransfer> element
        var compTransfer = (SVGFEComponentTransferElement)doc.CreateElementNS(SVGNamespace.SVG, "feComponentTransfer");
        filter.AppendChild(compTransfer);

        // 4. Add a <feFuncR> child that applies a simple linear transfer (slope = 1.2)
        var funcR = (SVGFEFuncRElement)doc.CreateElementNS(SVGNamespace.SVG, "feFuncR");
        funcR.SetAttribute("type", "linear");
        funcR.SetAttribute("slope", "1.2");   // increase red intensity
        compTransfer.AppendChild(funcR);

        // 5. Apply the filter to a rectangle so we can see the effect
        var rect = (SVGRectElement)doc.CreateElementNS(SVGNamespace.SVG, "rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "red");
        rect.SetAttribute("filter", "url(#myFilter)");
        root.AppendChild(rect);

        // 6. Save the result
        doc.Save("ComponentTransferExample.svg");
        Console.WriteLine("SVG saved – open ComponentTransferExample.svg to view the filter.");
    }
}
