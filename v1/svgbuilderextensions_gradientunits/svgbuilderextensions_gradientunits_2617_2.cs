using System.Drawing;                 // for Color
using Aspose.Svg;                     // core SVG types
using Aspose.Svg.Builder;             // fluent builder and extensions
using Aspose.Svg.Dom;                 // for SVGDocument

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Get the root <svg> builder.
        var svg = new SVGBuilder(doc);

        // 3. Add a linear gradient (id="myGrad").
        //    The overload with a configuration lambda lets us set stops.
        svg.AddLinearGradient(
                x1: 0, y1: 0,               // start point (0,0)
                x2: 200, y2: 0,             // end point (200,0)
                units: null,                // we will set units explicitly later
                spreadMethod: null,
                id: "myGrad",
                href: null,
                configure: g =>
                {
                    // Define two colour stops.
                    g.StopColor(offset: 0,   Color.Red);
                    g.StopColor(offset: 1,   Color.Blue);
                })
            // 4. Set gradientUnits to UserSpaceOnUse.
            .GradientUnits(CoordinateUnits.UserSpaceOnUse);

        // 5. Draw a rectangle that uses the gradient as its fill.
        svg.Rect(
                x: 10, y: 10,
                width: 180, height: 80,
                fill: "url(#myGrad)");   // reference the gradient by its id

        // 6. Save the SVG file.
        doc.Save("gradientUnits_example.svg");
    }
}
