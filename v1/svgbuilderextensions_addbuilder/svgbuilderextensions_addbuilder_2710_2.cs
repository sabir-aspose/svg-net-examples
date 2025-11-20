using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣  Create a rectangle builder that we will reuse.
        var rectBuilder = new SVGRectElementBuilder()
            .SetX(20)               // example configuration – any builder‑specific
            .SetY(30)
            .SetWidth(150)
            .SetHeight(80)
            .SetFill("orange");

        // 2️⃣  Build the root <svg> element.
        var svgBuilder = new SVGBuilder()
            .AddSvg(svg =>                     // <svg …>
            {
                // 3️⃣  Add a <defs> container.
                svg.AddDefs(defs =>           // <defs>
                {
                    // 4️⃣  Insert the predefined rectangle into <defs>
                    //    using AddBuilder.
                    defs.AddBuilder(rectBuilder);
                });
            });

        // 5️⃣  Create the document and save it.
        using var document = svgBuilder.Build();
        document.Save("output.svg");
    }
}
