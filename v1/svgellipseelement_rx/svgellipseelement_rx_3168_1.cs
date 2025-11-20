using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build an <ellipse> element:
        //    centre (cx,cy) = (100,80)
        //    horizontal radius (rx) = 60px
        //    vertical radius   (ry) = 40px
        var ellipse = new SVGEllipseElementBuilder(doc)
                        .Cx(100)          // centre X
                        .Cy(80)           // centre Y
                        .Rx(60)           // horizontal radius
                        .Ry(40)           // vertical radius
                        .Build();         // returns SVGEllipseElement

        // 3. Add the ellipse to the document root
        doc.RootElement.AppendChild(ellipse);

        // 4. Read back the horizontal radius via the Rx property
        double horizontalRadius = ellipse.Rx.BaseVal.Value; // 60
        Console.WriteLine($"Ellipse horizontal radius (rx) = {horizontalRadius}px");

        // 5. (Optional) Save the SVG to a file
        doc.Save("ellipse.svg");
    }
}
