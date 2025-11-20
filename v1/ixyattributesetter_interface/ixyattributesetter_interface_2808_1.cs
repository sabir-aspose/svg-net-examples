using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder interfaces
using Aspose.Svg.Dom;             // SVG DOM classes

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Obtain a builder for a <rect> element.
        //    The builder implements IXYAttributeSetter.
        var rectBuilder = svgDoc.CreateElementBuilder<SvgRectElement>();

        // 3. Set the x and y coordinates (via the IAttributeSetter method).
        //    The builder also implements IXAttributeSetter / IYAttributeSetter,
        //    but the only confirmed method is Attribute(name, value).
        rectBuilder.Attribute("x", "50");   // set x = 50
        rectBuilder.Attribute("y", "30");   // set y = 30

        // 4. Set other required attributes for the rectangle.
        rectBuilder.Attribute("width",  "120");
        rectBuilder.Attribute("height", "80");
        rectBuilder.Attribute("fill",   "steelblue");

        // 5. Append the built rectangle to the SVG root.
        svgDoc.RootElement.AppendChild(rectBuilder.Build());

        // 6. Save the SVG file (optional – just to see the result).
        svgDoc.Save("rectangle.svg");
        Console.WriteLine("SVG with positioned rectangle saved.");
    }
}
