using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Dom;           // SVG DOM classes (SVGDocument, SVGSVGElement, etc.)

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new SVGDocument();                     // empty document
        var svgRoot = (SVGSVGElement)doc.CreateElement("svg");
        doc.AppendChild(svgRoot);

        // 2. Create a rectangle that lives outside any document tree.
        SVGRect rect = svgRoot.CreateSVGRect();           // all values = 0

        // 3. Set the rectangle’s geometry.
        rect.X = 10;                                      // 10 user‑units from the left
        rect.Y = 20;                                      // 20 user‑units from the top
        rect.Width = 200;
        rect.Height = 100;

        // 4. Use the rectangle – for example, assign it to the root’s viewBox.
        svgRoot.ViewBox = rect;                           // viewBox now = "10 20 200 100"

        // 5. (Optional) Save the SVG to verify the result.
        doc.Save("output.svg");
        Console.WriteLine("SVG created with viewBox: " + svgRoot.ViewBox);
    }
}
