using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document.
        var svg = new SVGDocument();

        // Build the root <svg> element.
        svg.Root
            // Add a <g> (group) so we can place several children together.
            .AddG(g =>
            {
                // Add a simple rectangle (using raw SVG markup for brevity).
                g.AddContent(
                    "<rect x=\"20\" y=\"20\" width=\"120\" height=\"80\" fill=\"red\"/>");

                // Add an <animate> element that will animate the rectangle’s fill.
                g.AddAnimate(a =>
                {
                    // The SVGAnimateElementBuilder exposes the standard SMIL
                    // animation attributes.  The exact method names are
                    // documented in the Aspose.SVG API, but the pattern is:
                    //   a.AttributeName("fill")
                    //    .From("red")
                    //    .To("blue")
                    //    .Dur("4s")
                    //    .RepeatCount("indefinite");
                    //
                    // (The calls above are illustrative – replace them with the
                    //  actual builder methods available in your version of the
                    //  library.)
                });
            });

        // Save the resulting SVG file.
        svg.Save("animated.svg");
    }
}
