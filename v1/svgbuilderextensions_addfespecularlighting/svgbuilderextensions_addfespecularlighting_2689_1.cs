using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new SVGDocument();

        // 2. Create a filter definition.
        var filter = doc.RootElement()
                        .AddFilter(filterBuilder => filterBuilder
                            // 3. Add <feSpecularLighting> with a spot‑light source.
                            .AddFeSpecularLighting(
                                // configure the spot light
                                spot => spot.WithFeSpotLight(sp => 
                                    sp.SpecularExponent(20)          // focus of the highlight
                                      .X(0).Y(0).Z(50)               // position of the light
                                      .PointsAtX(0).PointsAtY(0).PointsAtZ(0)
                                      .SpecularExponent(30)),       // optional extra exponent on the light
                                // optional parameters (colour, specularConstant, etc.)
                                lightColor: System.Drawing.Color.White,
                                specularConstant: 1.0,
                                specularExponent: 30,
                                surfaceScale: 1,
                                // the result of this primitive will be stored in "specularResult"
                                result: "specularResult",
                                // configure the <feSpecularLighting> element itself (e.g., kernelUnitLength)
                                specular => specular.KernelUnitLength(1, 1)
                            )
                        );

        // 4. Apply the filter to a simple rectangle (just to have something to render).
        doc.RootElement()
           .AddRectangle(rect => rect
               .X(10).Y(10).Width(200).Height(100)
               .Fill("red")
               .Filter($"url(#{filter.Id})"));

        // 5. Save the SVG.
        doc.Save("SpecularLightingExample.svg");
    }
}
