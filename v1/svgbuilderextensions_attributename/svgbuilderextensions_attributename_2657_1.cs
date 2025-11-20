using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder extensions

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var svgDoc = new SvgDocument();

        // 2. Build a <circle> element (the animated target)
        var circle = svgDoc.RootElement()
                          .AddChild(
                              svgDoc.CreateElement("circle")
                                    .SetAttribute("cx", "50")
                                    .SetAttribute("cy", "50")
                                    .SetAttribute("r",  "40")
                                    .SetAttribute("fill", "red")
                          );

        // 3. Build an <animate> element that animates the circle's opacity
        var animate = svgDoc.CreateElement("animate")
                            .AttributeName("opacity")               // <-- the method we are demonstrating
                            .SetAttribute("from", "0")
                            .SetAttribute("to",   "1")
                            .SetAttribute("dur",  "2s")
                            .SetAttribute("repeatCount", "indefinite");

        // 4. Attach the animation to the circle
        circle.AppendChild(animate);

        // 5. Save the SVG file (or stream)
        svgDoc.Save("AnimatedCircle.svg");
        Console.WriteLine("SVG with animated opacity saved as AnimatedCircle.svg");
    }
}
