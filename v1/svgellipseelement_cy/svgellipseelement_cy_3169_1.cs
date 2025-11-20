using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SvgDocument();

        // 2. Build an <ellipse> element:
        //    cx = 80px, cy = 60px, rx = 40px, ry = 20px
        var ellipse = new SVGEllipseElementBuilder()
                          .Cx(80)               // centre X
                          .Cy(60)               // centre Y  <-- sets the 'cy' attribute
                          .Rx(40)               // horizontal radius
                          .Ry(20)               // vertical radius
                          .Build();             // returns SVGEllipseElement

        // 3. Append the ellipse to the root <svg> node
        doc.RootNode.AppendChild(ellipse);

        // 4. Read back the 'cy' value via the SVGEllipseElement.Cy property
        SVGAnimatedLength cyAnimated = ellipse.Cy;          // property from the context
        double cyValue = cyAnimated.BaseVal.Value;          // actual numeric value

        Console.WriteLine($"Ellipse centre Y (cy) = {cyValue} px");

        // 5. (optional) Save the SVG to a file
        doc.Save("ellipse.svg");
    }
}
