using Aspose.Svg;
using Aspose.Svg.Builder;          // contains SVGBuilderExtensions
using Aspose.Svg.Builder.Enums;   // contains the Restart enum

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var svgDoc = new SvgDocument();

        // Add a simple rectangle (the visual part of the animation)
        var rectBuilder = svgDoc.Root()
                                .AddRect(10, 10, 100, 100)
                                .SetFill("orange");

        // Add an <animate> element that moves the rectangle horizontally
        // (the builder returned implements IAnimationTimingAttributeSetter)
        var animateBuilder = rectBuilder.AddAnimate()
                                        .SetAttribute("attributeName", "x")
                                        .SetAttribute("from", "10")
                                        .SetAttribute("to", "200")
                                        .SetAttribute("dur", "4s")
                                        .SetAttribute("repeatCount", "indefinite")
                                        // ---- the part we are interested in ----
                                        .Restart(Restart.Always);   // set restart behavior

        // Save the SVG file
        svgDoc.Save("restart-example.svg");
    }
}
