using Aspose.Svg;
using Aspose.Svg.Builder;      // SVGPathElementBuilder, PathBuilder
using Aspose.Svg.Dom;          // SVGDocument, SVGPathElement

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty root <svg> element)
        var doc = new SVGDocument();

        // 2. Build a <path> element with a simple triangle shape
        var pathBuilder = new SVGPathElementBuilder()
            .D(p =>
            {
                p.MoveTo(20, 20);   // M 20 20
                p.LineTo(120, 20);  // L 120 20
                p.LineTo(70, 100);  // L 70 100
                p.ClosePath();      // Z
            });

        // 3. Convert the builder into a concrete SVGPathElement
        SVGPathElement pathElement = pathBuilder.Build();

        // 4. Optionally set a stroke and fill
        pathElement.SetAttribute("stroke", "black");
        pathElement.SetAttribute("fill", "lightblue");

        // 5. Append the path to the document and save
        doc.Root.AppendChild(pathElement);
        doc.Save("triangle.svg");
    }
}
