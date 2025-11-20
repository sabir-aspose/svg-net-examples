using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a <line> element: (x1=10, y1=20) → (x2=200, y2=150)
        var lineBuilder = new SVGLineElementBuilder()
            .X1(10)                     // x‑coordinate of start point
            .Y1(20)                     // y‑coordinate of start point (the method we are demonstrating)
            .X2(200)                    // x‑coordinate of end point
            .Y2(150);                   // y‑coordinate of end point

        // 3. Append the built line to the root <svg> element
        doc.RootElement.AppendChild(lineBuilder.Build());

        // 4. Optionally set a stroke so the line is visible
        doc.RootElement.SetAttribute("stroke", "black");
        doc.RootElement.SetAttribute("stroke-width", "2");

        // 5. Save the SVG file
        doc.Save("line_example.svg");
    }
}
