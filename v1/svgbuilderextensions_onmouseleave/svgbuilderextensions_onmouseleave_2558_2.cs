using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder extensions

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a rectangle element and attach an onmouseleave handler.
        //    The builder returned by AddRect implements ISVGElementBuilder &
        //    IGlobalEventAttributeSetter, so OnMouseLeave can be used.
        svgDoc.RootElement()
              .AddRect(10, 10, 200, 100)               // x, y, width, height
              .SetFill("orange")                       // optional styling
              .OnMouseLeave("alert('Mouse left the rectangle');");

        // 3. Save the SVG to a file.
        svgDoc.Save("RectangleWithMouseLeave.svg");
    }
}
