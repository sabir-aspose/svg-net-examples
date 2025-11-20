using System.Drawing;               // for Color
using Aspose.Svg;                    // core SVG types
using Aspose.Svg.Builder;            // builder extensions

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Add a rectangle to the root <svg> element.
        //    The builder returned by AddRect implements the required interfaces,
        //    so we can chain Fill and FillOpacity calls.
        svgDoc.Root()
              .AddRect(x: 20, y: 20, width: 150, height: 80)   // <rect …/>
              .Fill(Color.Crimson)                            // set fill colour
              .FillOpacity(0.35);                             // 35 % opaque

        // 3. Save the result.
        svgDoc.Save("RectangleWithOpacity.svg");
    }
}
