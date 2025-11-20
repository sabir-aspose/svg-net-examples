using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Dom.Svg.Filters;

class ComponentTransferDemo
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. <defs> – container for filter definitions
        var defs = (SVGDefsElement)doc.CreateElementNS(SVGNamespace.SVG, "defs");
        doc.RootElement.AppendChild(defs);

        // 3. <filter id="compTransfer">
        var filter = (SVGFilterElement)doc.CreateElementNS(SVGNamespace.SVG, "filter");
        filter.SetAttribute("id", "compTransfer");
        defs.AppendChild(filter);

        // 4. <feComponentTransfer> (the element we are interested in)
        var feCompTransfer = (SVGFEComponentTransferElement)doc.CreateElementNS(
                                 SVGNamespace.SVG, "feComponentTransfer");
        filter.AppendChild(feCompTransfer);

        // Optional: set the generic “x” attribute manually (there is no dedicated X property)
        feCompTransfer.Attributes["x"] = "0";
        feCompTransfer.Attributes["y"] = "0";

        // 5. <feFuncR type="linear" slope="0.5"/>
        var feFuncR = (SVGFEFuncRElement)doc.CreateElementNS(SVGNamespace.SVG, "feFuncR");
        feFuncR.SetAttribute("type", "linear");          // corresponds to SVGComponentTransferFunctionElement.Type
        feFuncR.SetAttribute("slope", "0.5");            // corresponds to SVGAnimatedNumber
        feCompTransfer.AppendChild(feFuncR);

        // 6. A rectangle that uses the filter
        var rect = (SVGRectElement)doc.CreateElementNS(SVGNamespace.SVG, "rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "red");
        rect.SetAttribute("filter", "url(#compTransfer)");
        doc.RootElement.AppendChild(rect);

        // 7. Save the result
        doc.Save("ComponentTransfer.svg");
        Console.WriteLine("SVG saved – open ComponentTransfer.svg to see the effect.");
    }
}
