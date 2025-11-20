using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new SVG document using the fluent builder.
        var svgDoc = new SVGDocument();

        // 2️⃣ Build the <svg> root element.
        svgDoc.Root.AddSvg(svg =>
        {
            // 2a️⃣ Add a <defs> section that will hold the filter definition.
            svg.AddDefs(defs =>
            {
                // 2b️⃣ Add a <filter> element (id = "shadow").
                defs.AddFilter(filter =>
                {
                    // 2c️⃣ Add the <feDropShadow> primitive.
                    // The exact overload is not documented, so we use placeholder arguments.
                    // Typical parameters are: dx, dy, stdDeviation, floodColor, floodOpacity, result.
                    filter.AddFeDropShadow(
                        dx: 2,                // horizontal offset
                        dy: 2,                // vertical offset
                        stdDeviation: 3,      // blur radius
                        floodColor: "#000000", // shadow colour
                        floodOpacity: 0.5,    // opacity
                        result: "shadow");    // optional result name
                });
            });

            // 3️⃣ Add a rectangle that uses the filter.
            svg.AddRect(rect =>
            {
                rect.X(10).Y(10).Width(100).Height(80)
                    .Fill("#ff0000")               // red fill
                    .Filter("url(#shadow)");        // apply the filter defined above
            });
        });

        // 4️⃣ Save the SVG to a file.
        svgDoc.Save("DropShadowExample.svg");
    }
}
