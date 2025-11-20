using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class SpotLightDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a filter that contains an feSpecularLighting primitive
        //    with a spot‑light source.
        doc.RootElement.AddFilter(filter =>
        {
            // feSpecularLighting (the effect)
            filter.AddFeSpecularLighting(
                // Light source builder – we use a spot light here
                spot =>
                {
                    spot.X(30)          // x‑coordinate of the light source
                        .Y(80)          // <-- set the y‑coordinate (our focus)
                        .Z(20)          // z‑coordinate (depth)
                        .SpecularExponent(10); // optional specular exponent
                },
                // optional parameters for the lighting effect (kept null for brevity)
                null, null, null, null, null, null, null, null,
                null, null, null, null, null, null,
                // final builder for the feSpecularLighting element (no extra config)
                null);
        });

        // 3. Retrieve the created <feSpotLight> element to read its Y value.
        var spotLight = doc.RootElement
                           .GetElementsByTagName("feSpotLight")[0] as SVGFESpotLightElement;

        if (spotLight != null)
        {
            // The Y property is an SVGAnimatedNumber – we read its base value.
            double yCoord = spotLight.Y.BaseVal.Value;
            Console.WriteLine($"Spot‑light Y coordinate = {yCoord}");
        }

        // (Optional) Save the SVG to verify the output.
        doc.Save("SpotLightExample.svg");
    }
}
