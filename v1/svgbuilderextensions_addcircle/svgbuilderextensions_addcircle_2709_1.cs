using System.Drawing;               // for Color
using Aspose.Svg;                  // core SVG types
using Aspose.Svg.Builder;          // builder extensions

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (size 200×200 px)
        using var document = new SVGDocument();
        var root = document.RootElement;

        // 2. Start the builder for the root <svg> element
        var svgBuilder = root.GetBuilder();

        // 3. Add a red circle, centre (100,100), radius 50 px
        svgBuilder.AddCircle(
            cx: 100,                     // centre X
            cy: 100,                     // centre Y
            r: 50,                       // radius
            fill: Color.Red,             // fill colour
            stroke: Color.Black,         // stroke colour
            strokeWidth: "2",            // stroke width (as string)
            configure: b => { }          // optional extra configuration
        );

        // 4. Save the SVG file
        document.Save("circle.svg");
    }
}
