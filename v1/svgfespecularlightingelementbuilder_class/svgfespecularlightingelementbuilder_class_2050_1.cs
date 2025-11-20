using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class SpecularLightingDemo
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new Document();                     // empty document
        var root = doc.RootElement;                   // <svg> element

        // 2. Create a filter definition.
        var filter = new SVGFilterElement(doc);
        filter.SetAttribute("id", "specularFilter");
        root.AppendChild(filter);

        // 3. Build the <feSpecularLighting> primitive.
        var specularBuilder = new SVGFESpecularLightingElementBuilder()
                                   .SpecularConstant(1.0)      // specularConstant
                                   .SpecularExponent(20.0)    // specularExponent
                                   .Attribute("surfaceScale", "2"); // optional extra attribute

        // 4. Create the element and add it to the filter.
        SVGFESpecularLightingElement specular = specularBuilder.Build(doc);
        filter.AppendChild(specular);

        // 5. (Optional) Add a light source – a simple point light.
        var pointLight = new SVGFEPointLightElement(doc);
        pointLight.SetAttribute("x", "50");
        pointLight.SetAttribute("y", "50");
        pointLight.SetAttribute("z", "200");
        specular.AppendChild(pointLight);

        // 6. Apply the filter to a rectangle so we can see the effect.
        var rect = new SVGRectElement(doc);
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "180");
        rect.SetAttribute("height", "180");
        rect.SetAttribute("fill", "orange");
        rect.SetAttribute("filter", "url(#specularFilter)");
        root.AppendChild(rect);

        // 7. Save the result.
        doc.Save("SpecularLighting.svg");
    }
}
