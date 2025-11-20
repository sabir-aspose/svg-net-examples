using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using var doc = new SVGDocument();

        // Add the root <svg> element
        doc.Root.AddSvg(svg =>
        {
            // Add a simple rectangle (the builder for <rect> is available in the API)
            svg.AddRect(rect =>
            {
                rect.X(10).Y(10).Width(80).Height(40).Fill("orange");
            });

            // Add an <animate> element that changes the rectangle's opacity.
            // The builder for <animate> implements IAnimationAdditionAttributeSetter,
            // therefore we can call Additive on it.
            svg.AddAnimate(anim =>
            {
                anim
                    .AttributeName("opacity")   // which attribute to animate
                    .From("0.5")                // start value
                    .To("1")                    // end value
                    .Dur("2s")                  // duration
                    .RepeatCount("indefinite") // repeat forever
                    .Additive("sum");           // <-- set additive to "sum"
            });
        });

        // Save the SVG to a file (optional, just to see the result)
        doc.Save("additive-example.svg");
    }
}
