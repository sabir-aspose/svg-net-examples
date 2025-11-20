using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Create a filter element
        var filter = new SVGFilterElement(doc);
        filter.Id = "pointLightFilter";

        // 3. Build a <fePointLight> element and set its coordinates
        var pointLight = new SVGFEPointLightElementBuilder()
                            .X(30)          // x‑coordinate
                            .Y(40)          // y‑coordinate (the property we are interested in)
                            .Z(50)          // z‑coordinate
                            .Build(doc);

        // 4. Add the point‑light to a lighting primitive (e.g., feSpecularLighting)
        var specular = new SVGFESpecularLightingElement(doc);
        specular.SpecularExponent = 1.5;
        specular.SurfaceScale = 1;
        specular.AddChild(pointLight);   // <feSpecularLighting> → <fePointLight>

        // 5. Add the lighting primitive to the filter
        filter.AddChild(specular);
        doc.RootElement.AppendChild(filter);

        // 6. Access the Y value via the SVGFEPointLightElement.Y property
        SVGAnimatedNumber yAnim = pointLight.Y;
        double yValue = yAnim.BaseVal;   // current y‑coordinate (40)

        Console.WriteLine($"Point‑light Y coordinate = {yValue}");

        // (Optional) Save the SVG to verify the filter
        doc.Save("pointLight.svg");
    }
}
