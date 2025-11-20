using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var doc = new SVGDocument();

        // Build an <ellipse> with centre (150,100) and radii 80 (horizontal) and 50 (vertical)
        doc.Root
           .AddEllipse()
           .Cx(150)               // x‑coordinate of centre
           .Cy(100)               // y‑coordinate of centre
           .Rx(80)                // horizontal radius (rx)
           .Ry(50)                // vertical radius (ry)
           .AddStyle("fill", "orange");   // optional styling

        // Save the SVG file
        doc.Save("ellipse.svg");
    }
}
