using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class SpotLightDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build the <feSpotLight> element
        var spotBuilder = new SVGFESpotLightElementBuilder()
            .Attribute("x", "150")                 // X‑position of the light
            .Attribute("y", "50")                  // Y‑position of the light
            .Attribute("z", "200")                 // Z‑position (depth)
            .SpecularExponent(20)                  // Controls highlight focus
            .LimitingConeAngle(30);                // Spotlight cone angle (degrees)

        // The builder creates the element inside the document
        SVGFESpotLightElement spotLight = spotBuilder.Build(doc);

        // 3. Create a <feSpecularLighting> filter primitive and attach the spot light
        var specular = new SVGFESpecularLightingElement(doc)
        {
            // Example standard attributes (you can set more if needed)
            SurfaceScale = new SVGAnimatedNumber(2),
            SpecularConstant = new SVGAnimatedNumber(1),
            SpecularExponent = new SVGAnimatedNumber(10)
        };
        specular.AppendChild(spotLight); // <-- spot light becomes a child node

        // 4. Wrap the filter primitive in a <filter> element and reference it from a shape
        var filter = new SVGFilterElement(doc);
        filter.Id = "spotLightFilter";
        filter.AppendChild(specular);
        doc.RootElement.AppendChild(filter);

        // Add a rectangle that uses the filter
        var rect = new SVGRectElement(doc)
        {
            X = new SVGAnimatedLength(20),
            Y = new SVGAnimatedLength(20),
            Width = new SVGAnimatedLength(200),
            Height = new SVGAnimatedLength(100),
            Fill = new SVGAnimatedPaint("orange")
        };
        rect.SetAttribute("filter", "url(#spotLightFilter)");
        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG
        doc.Save("SpotLightExample.svg");
        Console.WriteLine("SVG with <feSpotLight> saved as SpotLightExample.svg");
    }
}
