using System;
using Aspose.Svg;                 // Core Aspose.SVG namespace
using Aspose.Svg.Dom;            // DOM interfaces

class Program
{
    static void Main()
    {
        // 1. Obtain a browsing context – the simplest way is to create an empty SvgDocument.
        //    Every SvgDocument owns a browsing context that we can query.
        using (var svgDoc = new SvgDocument())
        {
            // 2. Get the DOM implementation from the context.
            IBrowsingContext ctx = svgDoc.BrowsingContext;
            IDOMImplementation domImpl = ctx.DOMImplementation;

            // 3. Create a fresh SVG document (namespace, root element name, no doctype).
            const string svgNs = "http://www.w3.org/2000/svg";
            Document newDoc = domImpl.CreateDocument(svgNs, "svg", null);

            // 4. Add a simple rectangle to the newly‑created document.
            var rect = newDoc.CreateElementNS(svgNs, "rect");
            rect.SetAttribute("x", "10");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "100");
            rect.SetAttribute("height", "50");
            rect.SetAttribute("fill", "steelblue");

            // Append the rectangle to the root <svg> element.
            newDoc.DocumentElement.AppendChild(rect);

            // 5. Save the document to a file.
            newDoc.Save("generated.svg");
        }

        Console.WriteLine("SVG file created successfully.");
    }
}
