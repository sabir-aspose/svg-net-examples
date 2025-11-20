using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Build an <ellipse> element:
        //    cx = 100px, cy = 80px, rx = 60px, ry = 30px
        var ellipseBuilder = new SVGEllipseElementBuilder()
                                 .Cx(100)               // centre X
                                 .Cy(80)                // centre Y
                                 .Rx(60)                // horizontal radius
                                 .Ry(30);               // vertical radius

        // 3. Append the built ellipse to the root <svg> element
        SVGEllipseElement ellipse = (SVGEllipseElement)doc.RootElement.AppendChild(ellipseBuilder.Build());

        // 4. Read the vertical radius (ry) back from the element
        SVGAnimatedLength ryAnimated = ellipse.Ry;          // the property from the API
        double ryValue = ryAnimated.BaseVal.Value;         // actual numeric value (in pixels)

        // 5. Output the value
        System.Console.WriteLine($"Ellipse vertical radius (ry) = {ryValue} px");

        // (Optional) Save the SVG to a file
        doc.Save("ellipse.svg");
    }
}
