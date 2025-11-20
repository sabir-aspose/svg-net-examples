using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Build the <switch> element.
        var switchBuilder = new SVGSwitchElementBuilder()
            // First alternative: a <g> with a red rectangle.
            .AddG(g =>
            {
                // <rect x="10" y="10" width="80" height="40" fill="red"/>
                g.AddRect(r => r
                    .SetAttribute("x", "10")
                    .SetAttribute("y", "10")
                    .SetAttribute("width", "80")
                    .SetAttribute("height", "40")
                    .SetAttribute("fill", "red"));
            })
            // Second alternative: an <svg> with a blue circle.
            .AddSvg(svg =>
            {
                // <circle cx="50" cy="50" r="30" fill="blue"/>
                svg.AddCircle(c => c
                    .SetAttribute("cx", "50")
                    .SetAttribute("cy", "50")
                    .SetAttribute("r", "30")
                    .SetAttribute("fill", "blue"));
            });

        // 3. Append the built <switch> to the root <svg> element of the document.
        doc.RootElement.AppendChild(switchBuilder.Build());

        // 4. Save the SVG file (or stream) – here we just write to console for demo.
        Console.WriteLine(doc.SaveToString());
    }
}
