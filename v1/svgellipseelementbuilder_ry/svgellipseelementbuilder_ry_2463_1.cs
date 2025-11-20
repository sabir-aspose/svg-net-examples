using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SvgDocument();

        // Build an <ellipse> element:
        //   centre at (150,100)  – Cx, Cy
        //   horizontal radius 80 – Rx
        //   vertical radius   40 – Ry (the method we are demonstrating)
        var ellipse = new SVGEllipseElementBuilder()
                        .Cx(150)                     // x‑coordinate of centre
                        .Cy(100)                     // y‑coordinate of centre
                        .Rx(80)                      // horizontal radius
                        .Ry(40)                      // vertical radius (Ry)
                        .Build();                    // creates the actual SvgEllipseElement

        // Add the ellipse to the document’s root <svg> element
        doc.Root.AppendChild(ellipse);

        // Save the SVG file
        doc.Save("ellipse.svg");
    }
}
