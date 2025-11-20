using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <line> element.
        var lineBuilder = new SVGLineElementBuilder()
            .SetAttribute("x1", "10")          // start‑point X
            .SetAttribute("y1", "20")          // start‑point Y
            .SetAttribute("x2", "200")         // end‑point X
            .SetAttribute("y2", "150")         // end‑point Y
            .SetAttribute("stroke", "black")  // line colour
            .SetAttribute("stroke-width", "2");

        // 3. Get the concrete SVGLineElement instance.
        SVGLineElement line = lineBuilder.Build();

        // 4. Append the line to the root <svg> element.
        doc.Root.AppendChild(line);

        // 5. Save the SVG file.
        doc.Save("SimpleLine.svg", new SvgSaveOptions());
    }
}
