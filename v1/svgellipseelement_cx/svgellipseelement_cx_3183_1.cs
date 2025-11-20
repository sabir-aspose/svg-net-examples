using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Builder;   // for the builder classes

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build an <ellipse> element and set its attributes
        var ellipse = new SVGEllipseElementBuilder()
                          .Cx(120, LengthType.Px)   // x‑coordinate of centre
                          .Cy(80,  LengthType.Px)   // y‑coordinate of centre
                          .Rx(60,  LengthType.Px)   // horizontal radius
                          .Ry(40,  LengthType.Px)   // vertical radius
                          .Build();

        // 3. Add the ellipse to the SVG root
        doc.RootElement.AppendChild(ellipse);

        // 4. Read the cx value via the SVGEllipseElement.Cx property
        var ellipseElement = (SVGEllipseElement)ellipse;
        SVGAnimatedLength cxAnimated = ellipseElement.Cx;

        // The current (base) value of the centre‑x coordinate
        double cxValue = cxAnimated.BaseVal.Value;   // BaseVal holds the static value

        Console.WriteLine($"Ellipse centre X (cx) = {cxValue} px");

        // (Optional) Save the SVG to a file
        doc.Save("ellipse.svg");
    }
}
