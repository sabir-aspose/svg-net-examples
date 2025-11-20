using System;
using Aspose.Svg;                 // core SVG types
using Aspose.Svg.Builder;        // element builders
using Aspose.Svg.Dom;            // DOM manipulation (if needed)

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty root <svg> element)
        var doc = new SvgDocument();

        // 2. Build an <ellipse> element:
        //    • centre at (cx = 120, cy = 80)
        //    • horizontal radius 60, vertical radius 30
        var ellipseBuilder = new SVGEllipseElementBuilder()
                                 .Cx(120)                 // x‑centre
                                 .Cy(80)                  // y‑centre  <-- the call you are interested in
                                 .Rx(60)                  // horizontal radius
                                 .Ry(30);                 // vertical radius

        // 3. Convert the builder into a concrete SVG element and add it to the document
        SvgElement ellipse = ellipseBuilder.Build();   // Build() is the standard way to obtain the element
        doc.Root.AppendChild(ellipse);

        // 4. Save the SVG file
        doc.Save("ellipse.svg");
        Console.WriteLine("SVG with ellipse saved.");
    }
}
