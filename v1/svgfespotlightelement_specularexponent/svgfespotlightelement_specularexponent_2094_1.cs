using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <defs> element that will hold the filter
        var defs = doc.RootElement.AppendChild(doc.CreateElement("defs"));

        // 3. Create a filter element
        var filter = (SVGFilterElement)defs.AppendChild(
            doc.CreateElement("filter", new { id = "mySpecular" })
        );

        // 4. Add an feSpecularLighting primitive that uses a point light source.
        //    The builder for the point light lets us set the specularExponent.
        filter.AddFeSpecularLighting(
            pointLightBuilder => pointLightBuilder
                .X(0)                     // light position X
                .Y(0)                     // light position Y
                .Z(30)                    // light position Z
                .SpecularExponent(30),    // <-- focus of the specular highlight
            specularConstant: 1.0,
            surfaceScale: 1.0,
            result: "specOut"
        );

        // 5. Retrieve the generated <feSpotLight> element and read its SpecularExponent
        var spotLight = (SVGFESpotLightElement)filter.GetElementsByTagName("feSpotLight")[0];
        double exponent = spotLight.SpecularExponent.BaseVal;   // current value

        Console.WriteLine($"SpecularExponent on the spot light = {exponent}");
    }
}
