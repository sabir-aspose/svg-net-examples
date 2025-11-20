using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <path> that will be used by <textPath>.
        var path = (SVGPathElement)doc.CreateElementNS(SVGNamespace.SVG, "path");
        path.SetAttribute("id", "myPath");
        path.SetAttribute("d", "M 10 80 C 40 10, 65 10, 95 80");   // simple curve
        path.SetAttribute("stroke", "black");
        path.SetAttribute("fill", "none");
        doc.RootElement.AppendChild(path);

        // 3. Create a <text> element that will contain the <textPath>.
        var text = (SVGTextElement)doc.CreateElementNS(SVGNamespace.SVG, "text");
        doc.RootElement.AppendChild(text);

        // 4. Create the <textPath> element, reference the path via href.
        var textPath = (SVGTextPathElement)doc.CreateElementNS(SVGNamespace.SVG, "textPath");
        textPath.SetAttribute("href", "#myPath");   // ISVGURIReference usage
        textPath.TextContent = "Hello, Aspose.SVG!";
        text.AppendChild(textPath);

        // 5. Read the current 'method' attribute (defaults to "align").
        SVGAnimatedEnumeration method = textPath.Method;
        Console.WriteLine($"textPath method = {method.BaseVal}");

        // 6. Save the SVG so you can view the result.
        doc.Save("TextOnPath.svg");
    }
}
