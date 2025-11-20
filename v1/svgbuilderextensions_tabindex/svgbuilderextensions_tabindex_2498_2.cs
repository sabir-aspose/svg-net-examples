using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var document = new SVGDocument();

        // 2. Build the root <svg> element.
        document.RootElement()
                .AddSvg(svg =>
                {
                    // 3. Add a <rect> element inside the <svg>.
                    svg.AddRect(rect =>
                    {
                        rect.X(20)               // x‑position
                            .Y(20)               // y‑position
                            .Width(150)          // width
                            .Height(100)         // height
                            .Fill("steelblue")   // fill colour
                            .Tabindex(5);        // <-- set tabindex
                    });
                });

        // 4. Write the SVG to a file.
        document.Save("output.svg");
    }
}
