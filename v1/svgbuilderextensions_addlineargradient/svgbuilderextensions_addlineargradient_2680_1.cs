using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Get the root <svg> element builder.
        var svgBuilder = doc.RootElement.Builder();

        // 3. Add a linear gradient definition.
        //    Gradient goes from (0,0) to (0,1) in objectBoundingBox coordinates.
        svgBuilder.AddLinearGradient(
            x1: 0.0,                     // x1
            y1: 0.0,                     // y1
            x2: 0.0,                     // x2
            y2: 1.0,                     // y2
            gradientUnits: CoordinateUnits.ObjectBoundingBox,
            spreadMethod: SpreadMethod.Pad,
            id: "myGrad",                // give the gradient an id
            configure: grad =>
            {
                // Add two stops – the exact API for stops is documented in the SDK.
                // Here we use the typical AddStop method (see SVGLinearGradientElementBuilder).
                grad.AddStop(0.0,   new SVGStopColor("red"));
                grad.AddStop(1.0,   new SVGStopColor("blue"));
            });

        // 4. Draw a rectangle that uses the gradient as its fill.
        svgBuilder.AddRect(
            x: 10, y: 10, width: 200, height: 100,
            fill: "url(#myGrad)",          // reference the gradient by id
            stroke: "black",
            id: "rect1");

        // 5. Save the SVG file.
        doc.Save("LinearGradientExample.svg", new SvgSaveOptions());
    }
}
