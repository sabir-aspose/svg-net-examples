using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var doc = new SVGDocument();

        // Add the root <svg> element
        doc.Root.AddSvg(svg =>
        {
            // Add a simple rectangle that will be animated
            svg.AddRect(rect =>
            {
                rect.Width(150).Height(100).Fill("orange");

                // Add an <animate> element that changes the rectangle's opacity
                rect.AddAnimate(anim =>
                {
                    // Animate the "opacity" attribute from 1 → 0
                    anim.AttributeName("opacity")
                        .From(1)                 // start value
                        .To(0)                   // end value
                        // The animation should stop after 4 seconds
                        .End(e => e.Offset(4));  // <-- use of End<TBuilder>
                });
            });
        });

        // Save the SVG file
        doc.Save("AnimatedRect.svg");
    }
}
