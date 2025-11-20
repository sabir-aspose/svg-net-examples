using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SvgDocument();

        // 2. Build an <fePointLight> element and set its Z coordinate to 20
        var pointLightBuilder = new SVGFEPointLightElementBuilder()
                                    .Z(20.0);               // <-- sets the ‘z’ attribute

        // 3. Obtain the concrete element from the builder
        // (the builder follows the fluent pattern and finally creates the element)
        SVGFEPointLightElement pointLight = pointLightBuilder.Build();

        // 4. Add the element to a filter primitive (e.g. feSpecularLighting)
        var specularLighting = new SVGFESpecularLightingElement();
        specularLighting.AppendChild(pointLight);
        doc.RootElement.AppendChild(specularLighting);

        // 5. Read back the Z value via the Z property
        SVGAnimatedNumber zAnim = pointLight.Z;   // property from the context
        double zValue = zAnim.BaseVal;            // current (base) value of the attribute

        System.Console.WriteLine($"fePointLight Z = {zValue}");
    }
}
