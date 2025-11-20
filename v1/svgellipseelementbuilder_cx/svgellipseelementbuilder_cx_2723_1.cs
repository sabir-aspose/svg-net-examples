using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var document = new SvgDocument();

        // Build an <ellipse> element:
        //   cx = 150px, cy = 100px, rx = 80px, ry = 50px
        var ellipseBuilder = new SVGEllipseElementBuilder()
                                 .Cx(150)                 // x‑center (default unit = px)
                                 .Cy(100)                 // y‑center
                                 .Rx(80)                  // horizontal radius
                                 .Ry(50);                 // vertical radius

        // Append the built element to the root <svg> node
        document.RootNode.AppendChild(ellipseBuilder.Build());

        // Save the SVG to a file (or stream)
        document.Save("ellipse.svg");
    }
}
