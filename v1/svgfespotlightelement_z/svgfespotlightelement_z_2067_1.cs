using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty canvas)
        var doc = new SVGDocument();

        // 2. Build a <feSpotLight> element with a specific Z coordinate
        var spotLight = new SVGFESpotLightElementBuilder()
                            .X(10)               // x‑coordinate of the light source
                            .Y(20)               // y‑coordinate of the light source
                            .Z(30)               // **z‑coordinate** – the value we are interested in
                            .SpecularExponent(1) // optional – controls highlight focus
                            .Build();            // creates the actual SVGFESpotLightElement

        // 3. Add the spot‑light to a <feSpecularLighting> filter primitive
        var specular = new SVGFESpecularLightingElement();
        specular.AppendChild(spotLight);
        doc.RootElement.AppendChild(specular);

        // 4. Read back the Z value through the SVGAnimatedNumber wrapper
        SVGAnimatedNumber zAnim = spotLight.Z;
        double zValue = zAnim.BaseVal;   // the concrete numeric value (30 in this case)

        System.Console.WriteLine($"Spot‑light Z coordinate = {zValue}");
    }
}
