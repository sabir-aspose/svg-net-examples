using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new empty SVG document
        var svgDoc = new SVGDocument();

        // 2️⃣ Build a filter that uses diffuse lighting with a distant light source
        var filterBuilder = new SVGFilterElementBuilder()
            .AddFeDiffuseLighting(
                // configure the diffuse lighting primitive
                dl => dl
                    .DiffuseConstant(1.0)          // optional – default is 1
                    .SurfaceScale(1.0)             // optional – default is 1
                    // 3️⃣ Add a distant light source (azimuth 45°, elevation 30°)
                    .WithFeDistantLight(light => light
                        .Azimuth(45)                // direction on the XY‑plane (degrees)
                        .Elevation(30)              // elevation angle (degrees)
                    )
            );

        // 4️⃣ Append the filter to the <defs> section of the SVG
        var defs = svgDoc.RootElement.AppendChild(new SVGDefsElement(svgDoc));
        defs.AppendChild(filterBuilder.Build());

        // 5️⃣ Apply the filter to a simple rectangle so we can see the effect
        var rect = new SVGRectElement(svgDoc)
        {
            X = 10, Y = 10, Width = 180, Height = 100,
            Fill = new SVGPaint("orange")
        };
        rect.SetAttribute("filter", "url(#" + filterBuilder.Id + ")");
        svgDoc.RootElement.AppendChild(rect);

        // 6️⃣ Save the result
        svgDoc.Save("DistantLightFilter.svg");
        Console.WriteLine("SVG with feDistantLight saved.");
    }
}
