using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Drawing;   // for Unit if you need to convert angles (optional)

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty)
        var doc = new SVGDocument();

        // 2. Build an <feDistantLight> element
        //    – azimuth  = 45° (light coming from the top‑right)
        //    – elevation = 30° (light 30° above the XY‑plane)
        var distantLightBuilder = new SVGFEDistantLightElementBuilder()
                                      .Azimuth(45)          // ← sets the azimuth attribute
                                      .Elevation(30);       // optional, also available

        // 3. Use the builder inside a filter (example with a diffuse‑lighting filter)
        var filterBuilder = new SVGFilterElementBuilder()
                                .Id("myFilter")
                                .AddChild(distantLightBuilder);   // attach the light source

        // 4. Add the filter to the document’s <defs> section
        doc.RootElement.AppendChild(filterBuilder.Build());

        // 5. (Optional) Save the SVG to see the result
        doc.Save("distantLight.svg");
    }
}
