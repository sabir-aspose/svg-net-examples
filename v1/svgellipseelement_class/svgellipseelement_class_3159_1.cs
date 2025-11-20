using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Build an <ellipse> element: centre (150,100), radii 80 (x) and 50 (y).
        var ellipseBuilder = new SVGEllipseElementBuilder()
                                 .Cx(150)               // x‑coordinate of centre
                                 .Cy(100)               // y‑coordinate of centre
                                 .Rx(80)                // horizontal radius
                                 .Ry(50);               // vertical radius

        // 3. Append the built element to the root <svg>.
        SVGEllipseElement ellipse = (SVGEllipseElement)doc.RootElement.AppendChild(ellipseBuilder.Build());

        // 4. (Optional) read back one of the animated lengths.
        double cx = ellipse.Cx.BaseVal.Value;   // 150
        System.Console.WriteLine($"Ellipse centre X = {cx}");

        // 5. Save the SVG file.
        doc.Save("ellipse.svg");
    }
}
