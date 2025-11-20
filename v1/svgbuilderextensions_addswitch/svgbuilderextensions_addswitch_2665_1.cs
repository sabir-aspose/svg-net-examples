using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document (root <svg> element)
        var svgDoc = new SVGDocument();

        // Use the builder to add a <switch> element
        svgDoc.Builder
            .AddSwitch(switchBuilder =>
            {
                // First alternative: a simple rectangle
                switchBuilder.AddRect(rect =>
                {
                    rect.SetAttribute("x", "10")
                        .SetAttribute("y", "10")
                        .SetAttribute("width", "80")
                        .SetAttribute("height", "40")
                        .SetAttribute("fill", "lightblue");
                });

                // Second alternative: a group with a circle (shown when the first is not supported)
                switchBuilder.AddG(g =>
                {
                    g.AddCircle(circle =>
                    {
                        circle.SetAttribute("cx", "50")
                              .SetAttribute("cy", "30")
                              .SetAttribute("r", "20")
                              .SetAttribute("fill", "orange");
                    });
                });
            })
            .Save("output.svg");   // Save the generated SVG
    }
}
