using System.Drawing;                 // for Color
using Aspose.Svg;                     // core SVG classes
using Aspose.Svg.Builder;             // fluent builders
using Aspose.Svg.Filters;             // filter‑related classes

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Define a filter that contains a diffuse‑lighting primitive.
        doc.Root().AddFilter("diffuseFilter", filter =>
        {
            // Add <feDiffuseLighting> and configure it.
            filter.AddFeDiffuseLighting(fe =>
            {
                // Light intensity (default 1.0 is fine, but we set it explicitly).
                fe.DiffuseConstant(1.0);

                // Set the colour of the light source.
                fe.LightingColor(Color.White);
            });
        });

        // 3. Draw a rectangle and apply the filter we just created.
        doc.Root().AddRect(rect =>
        {
            rect.Width(200)
                .Height(150)
                .Fill(Color.Crimson)               // solid fill so the effect is visible
                .Filter("url(#diffuseFilter)");    // reference the filter by its id
        });

        // 4. Save the SVG.
        doc.Save("DiffuseLightingExample.svg");
    }
}
