using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Add a <switch> element to the root.
        svgDoc.RootElement.AddSwitch(switchBuilder =>
        {
            // First <g> inside the switch – a red rectangle.
            switchBuilder.AddG(gBuilder =>
            {
                // Configure the group (e.g., give it an id).
                gBuilder.SetAttribute("id", "group1");

                // Add a rectangle to the group.
                gBuilder.AddRect(rect =>
                {
                    rect.SetAttribute("x", "10")
                        .SetAttribute("y", "10")
                        .SetAttribute("width", "80")
                        .SetAttribute("height", "40")
                        .SetAttribute("fill", "red");
                });
            });

            // Second <g> inside the switch – a blue circle.
            switchBuilder.AddG(gBuilder =>
            {
                gBuilder.SetAttribute("id", "group2");

                gBuilder.AddCircle(circle =>
                {
                    circle.SetAttribute("cx", "50")
                          .SetAttribute("cy", "70")
                          .SetAttribute("r", "20")
                          .SetAttribute("fill", "blue");
                });
            });
        });

        // 3. Save the SVG file.
        svgDoc.Save("SwitchWithGroups.svg");
    }
}
