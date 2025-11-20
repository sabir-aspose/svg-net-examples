using System.Drawing;                 // for Color
using Aspose.Svg;                      // SVGDocument, etc.
using Aspose.Svg.Builder;              // builder extensions

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a filter that contains a diffuse‑lighting effect
        doc.RootElement.AddFilter("myFilter", filter =>
        {
            // Add <feDiffuseLighting> and configure a distant light source
            filter.AddFeDiffuseLighting(
                // Light source configuration (45°, 45°)
                light => light.DistantLight(45, 45),

                // All other optional parameters are omitted (null / default)
                null, null, null, null, null, null, null, null, null, null, null,

                // Builder for the <feDiffuseLighting> element itself
                fe => fe
                        // 3. Set the colour of the light
                        .LightingColor(Color.Gold)
            );
        });

        // 4. Draw a rectangle and apply the filter we just created
        doc.RootElement.AddRect(20, 20, 160, 120, rect =>
        {
            rect.Fill(Color.Red)                     // red fill
                .Filter("url(#myFilter)");           // use the filter
        });

        // 5. Save the SVG file
        doc.Save("lighting-example.svg");
    }
}
